using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace TheZjazd.Game.Tests
{
    public class EctsWalletTests
    {
        [Test]
        public void StartsAtZero()
        {
            Assert.AreEqual(0f, new EctsWallet().Total);
        }

        [Test]
        public void AddEctsIncreasesTotal()
        {
            var wallet = new EctsWallet();
            wallet.AddEcts(2.5f);
            wallet.AddEcts(1f);
            Assert.AreEqual(3.5f, wallet.Total, 0.0001f);
        }

        [Test]
        public void AddEctsRaisesChangedWithNewTotal()
        {
            var wallet = new EctsWallet();
            var received = new List<float>();
            wallet.Changed += total => received.Add(total);

            wallet.AddEcts(2f);
            wallet.AddEcts(0.5f);

            CollectionAssert.AreEqual(new[] { 2f, 2.5f }, received);
        }

        [Test]
        public void AddingZeroStillRaisesChanged()
        {
            // The exam can pay out 0 ECTS; refreshing the HUD then is harmless.
            var wallet = new EctsWallet();
            var received = new List<float>();
            wallet.Changed += total => received.Add(total);

            wallet.AddEcts(0f);

            CollectionAssert.AreEqual(new[] { 0f }, received);
        }

        [Test]
        public void TotalSurvivesUnitySerialization()
        {
            // Unity saves and restores serialized fields when scripts are recompiled during Play mode.
            var wallet = new EctsWallet();
            wallet.AddEcts(3.5f);

            var restored = JsonUtility.FromJson<EctsWallet>(JsonUtility.ToJson(wallet));

            Assert.AreEqual(3.5f, restored.Total, 0.0001f);
        }
    }
}
