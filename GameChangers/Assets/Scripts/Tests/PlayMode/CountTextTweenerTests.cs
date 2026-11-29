using System.Collections;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.TestTools;

namespace GameChangers.Tests.PlayMode {
    public sealed class CountTextTweenerTests {
        [UnityTest]
        public IEnumerator SpendingDuringCountUpShowsNewBalanceImmediately() => UniTask.ToCoroutine(async () => {
            var label = new GameObject("Test Counter", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            var counter = new CountTextTweener(label, static amount => amount.ToString());

            try {
                counter.Set(200);
                counter.Set(1000);
                Assert.That(label.text, Is.EqualTo("200"));

                counter.Set(900);
                Assert.That(label.text, Is.EqualTo("900"));
                await UniTask.NextFrame();
                Assert.That(label.text, Is.EqualTo("900"));
            } finally {
                counter.Kill();
                Object.Destroy(label.gameObject);
            }
        });
    }
}