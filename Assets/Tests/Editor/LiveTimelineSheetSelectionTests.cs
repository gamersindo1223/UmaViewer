using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveTimelineSheetSelectionTests
    {
        readonly List<LiveTimelineWorkSheet> owned = new List<LiveTimelineWorkSheet>();
        LiveTimelineWorkSheet Sheet(LiveTimelineDefine.SheetIndex phase, int variation, bool enabled = true, bool variant = false)
        {
            var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
            sheet.SheetType = phase; sheet.SheetVariationId = variation;
            sheet.enableAtRuntime = enabled; sheet.IsVariationSheet = variant;
            owned.Add(sheet); return sheet;
        }
        [TearDown]
        public void Cleanup() { foreach (var sheet in owned) Object.DestroyImmediate(sheet); owned.Clear(); }

        [Test]
        public void LastExactVariationWinsWithoutReorderingRawAssets()
        {
            var basis = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 0);
            var first = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 1, true, true);
            var last = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 1, false, false);
            var raw = new[] { basis, first, last };
            var selection = new LiveTimelineSheetSelection(raw, 1);
            selection.SelectStartup(false);
            Assert.That(selection.Current, Is.SameAs(last));
            Assert.That(selection.MatchedVariation, Is.True);
            Assert.That(selection.Current.enableAtRuntime, Is.False, "Enable gates evaluation, not table selection.");
            Assert.That(raw, Is.EqualTo(new[] { basis, first, last }));
            Assert.That(new LiveTimelineSheetSelection(raw, 0).Current, Is.SameAs(basis));
        }

        [Test]
        public void UnmatchedVariationRetainsLastPerPhaseInsteadOfGuessingZero()
        {
            var basis = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 0);
            var variant = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 8, true, true);
            var selection = new LiveTimelineSheetSelection(new[] { basis, variant }, 7);
            Assert.That(selection.MatchedVariation, Is.False);
            Assert.That(selection.Current, Is.SameAs(variant));
        }

        [Test]
        public void PhasesAreSequentialNotSimultaneousCameraSheets()
        {
            var post = Sheet(LiveTimelineDefine.SheetIndex.AfterLiveSkit, 0);
            var main = Sheet(LiveTimelineDefine.SheetIndex.MainLive, 0);
            var pre = Sheet(LiveTimelineDefine.SheetIndex.PreLiveSkit, 0);
            var selection = new LiveTimelineSheetSelection(new[] { post, main, pre }, 0);
            Assert.That(selection.IsSequential, Is.True);
            Assert.That(selection.Current, Is.SameAs(pre));
            Assert.That(selection.SelectStartup(true), Is.False);
            Assert.That(selection.Current, Is.SameAs(main));
            Assert.That(selection.MoveNext(), Is.True);
            Assert.That(selection.Current, Is.SameAs(post));
            Assert.That(selection.MoveNext(), Is.False);
        }

        [Test]
        public void MissingAdjacentPhaseIsNotSkipped()
        {
            var pre = Sheet(LiveTimelineDefine.SheetIndex.PreLiveSkit, 0);
            var post = Sheet(LiveTimelineDefine.SheetIndex.AfterLiveSkit, 0);
            var selection = new LiveTimelineSheetSelection(new[] { pre, post }, 0);
            Assert.That(selection.IsSequential, Is.True);
            Assert.That(selection.MoveNext(), Is.False);
            Assert.Throws<InvalidOperationException>(() => selection.SelectStartup(true));
        }
    }
}
