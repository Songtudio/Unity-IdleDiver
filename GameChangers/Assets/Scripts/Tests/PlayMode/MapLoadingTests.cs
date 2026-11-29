using System;
using System.Collections;
using System.Threading;
using Common;
using Cysharp.Threading.Tasks;
using Map;
using NUnit.Framework;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement;
using UnityEngine.TestTools;

namespace GameChangers.Tests.PlayMode {
    public sealed class MapLoadingTests {
        private const string Map1 = "Assets/Scriptable Objects/Map_1.asset";
        private const string Map2 = "Assets/Scriptable Objects/Map_2.asset";

        [UnityTest]
        public IEnumerator MapReplacementReleasesPreviousHandleAndRetainsActiveMap() => UniTask.ToCoroutine(async () => {
            var loader = new MapLoader();
            var first = await AddressableHelper.LoadAsync<MapInfo>(Map1, CancellationToken.None);
            var firstLease = first;
            MapInfo active = null;

            try {
                await loader.ApplyAsync(1, map => active = map, CancellationToken.None);
                AddressableHelper.Release(ref first);
                Assert.That(firstLease.IsValid(), Is.True);
                Assert.That(active.stageNumber, Is.EqualTo(1));

                await loader.ApplyAsync(2, map => active = map, CancellationToken.None);
                Assert.That(firstLease.IsValid(), Is.False);
                Assert.That(active.stageNumber, Is.EqualTo(2));
            } finally {
                AddressableHelper.Release(ref first);
                loader.Release();
            }
        });

        [UnityTest]
        public IEnumerator FailedApplicationReleasesCandidateAndRetainsPreviousMap() => UniTask.ToCoroutine(async () => {
            var loader = new MapLoader();
            var previous = await AddressableHelper.LoadAsync<MapInfo>(Map1, CancellationToken.None);
            var prevLease = previous;
            var candidate = default(AsyncOperationHandle<MapInfo>);

            try {
                await loader.ApplyAsync(1, static _ => { }, CancellationToken.None);
                AddressableHelper.Release(ref previous);
                candidate = await AddressableHelper.LoadAsync<MapInfo>(Map2, CancellationToken.None);
                var candidateLease = candidate;
                var rejected = new InvalidOperationException("테스트에서 맵 적용을 거부했어요.");

                try {
                    await loader.ApplyAsync(2, _ => throw rejected, CancellationToken.None);
                    Assert.Fail("실패한 맵 적용이 완료됐어요.");
                } catch (InvalidOperationException exception) when (ReferenceEquals(exception, rejected)) {
                    AddressableHelper.Release(ref candidate);
                    // Addressables가 지연된 완료 콜백의 참조까지 해제할 때까지 기다림.
                    await UniTask.WaitUntil(() => !candidateLease.IsValid())
                        .Timeout(TimeSpan.FromSeconds(4));
                    Assert.That(prevLease.IsValid(), Is.True);
                }
            } finally {
                AddressableHelper.Release(ref previous);
                AddressableHelper.Release(ref candidate);
                loader.Release();
            }
        });

        [UnityTest]
        public IEnumerator CanceledAndMissingMapRequestsAllowSubsequentLoad() => UniTask.ToCoroutine(async () => {
            var loader = new MapLoader();
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            const int missingStage = -1;
            const string missingMap = "Map_-1.asset";
            var previousHandler = ResourceManager.ExceptionHandler;

            try {
                try {
                    await loader.ApplyAsync(1, static _ => Assert.Fail("취소된 맵이 적용됐어요."), cts.Token);
                    Assert.Fail("로드가 취소되지 않았어요.");
                } catch (OperationCanceledException) {
                }

                ResourceManager.ExceptionHandler = (handle, error) => {
                    if (!error.Message.Contains(missingMap)) {
                        previousHandler?.Invoke(handle, error);
                    }
                };
                try {
                    await loader.ApplyAsync(missingStage, static _ => Assert.Fail("누락된 맵이 적용됐어요."), CancellationToken.None);
                    Assert.Fail("존재하지 않는 맵이 로드됐어요.");
                } catch (InvalidOperationException exception) {
                    Assert.That(exception.Message, Does.Contain(missingMap));
                }

                MapInfo active = null;
                await loader.ApplyAsync(1, map => active = map, CancellationToken.None);
                Assert.That(active, Is.Not.Null);
                Assert.That(active.stageNumber, Is.EqualTo(1));
            } finally {
                ResourceManager.ExceptionHandler = previousHandler;
                loader.Release();
            }
        });
    }
}