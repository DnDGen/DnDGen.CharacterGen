using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class RequiredFeatDataSelectionTests
    {
        private RequiredFeatDataSelection requiredFeatSelection;
        private List<Feat> otherFeats;

        [SetUp]
        public void Setup()
        {
            requiredFeatSelection = new RequiredFeatDataSelection();
            otherFeats = new List<Feat>();
        }

        [Test]
        public void RequiredFeatInitialized()
        {
            Assert.That(requiredFeatSelection.Feat, Is.Empty);
            Assert.That(requiredFeatSelection.Focus, Is.Empty);
        }

        [Test]
        public void SectionCountIs2()
        {
            Assert.That(requiredFeatSelection.SectionCount, Is.EqualTo(2));
        }

        [Test]
        public void SeparatorIsHash()
        {
            Assert.That(requiredFeatSelection.Separator, Is.EqualTo('#'));
        }

        [Test]
        public void DelimiterIsPipe()
        {
            Assert.That(RequiredFeatDataSelection.Delimiter, Is.EqualTo('|'));
        }

        [TestCase("")]
        [TestCase("focus 1")]
        public void Map_FromString_ReturnsSelection(string focus)
        {
            var data = new string[requiredFeatSelection.SectionCount];
            data[DataIndexConstants.RequiredFeatData.FeatIndex] = "feat 1";
            data[DataIndexConstants.RequiredFeatData.FocusIndex] = focus;

            var newSelection = RequiredFeatDataSelection.Map(data);
            Assert.That(newSelection.Feat, Is.EqualTo("feat 1"));
            Assert.That(newSelection.Focus, Is.EqualTo(focus));
        }

        [TestCase("")]
        [TestCase("focus 1")]
        public void Map_FromSelection_ReturnsString(string focus)
        {
            var newSelection = new RequiredFeatDataSelection { Feat = "feat 1", Focus = focus };

            var data = RequiredFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "feat 1", focus }));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = new string[requiredFeatSelection.SectionCount];
            data[DataIndexConstants.RequiredFeatData.FeatIndex] = "feat 1";
            data[DataIndexConstants.RequiredFeatData.FocusIndex] = "focus 1";

            var newSelection = requiredFeatSelection.MapTo(data);
            Assert.That(newSelection.Feat, Is.EqualTo("feat 1"));
            Assert.That(newSelection.Focus, Is.EqualTo("focus 1"));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = new RequiredFeatDataSelection { Feat = "feat 1", Focus = "focus 1" };

            var data = requiredFeatSelection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "feat 1", "focus 1" }));
        }

        [Test]
        public void RequirementMetIfOtherFeatsContainFeatName()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[1].Name = "feat2";

            requiredFeatSelection.Feat = "feat2";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfOtherFeatDoNotContainFeatName()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[1].Name = "feat2";

            requiredFeatSelection.Feat = "feat3";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementMetIfOtherFeatsContainFeatNAmeAndNoRequiredFocus()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[1].Name = "feat2";
            otherFeats[1].Foci = new[] { "focus" };

            requiredFeatSelection.Feat = "feat2";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementMetIfOtherFeatsContainFeatNameAndRequiredFocusIsOnFeat()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[1].Name = "feat2";
            otherFeats[1].Foci = new[] { "focus" };

            requiredFeatSelection.Feat = "feat2";
            requiredFeatSelection.Focus = "focus";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementMetIfOtherFeatsContainFeatNameAndRequiredFocusIsOnAtLeastOneFeat()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat2";
            otherFeats[0].Foci = new[] { "other focus", "focus" };

            requiredFeatSelection.Feat = "feat2";
            requiredFeatSelection.Focus = "focus";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfOtherFeatsContainFeatNameAndRequiredFocusIsNotOnMatchingFeat()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[0].Foci = new[] { "focus" };
            otherFeats[1].Name = "feat2";
            otherFeats[1].Foci = new[] { "other focus" };

            requiredFeatSelection.Feat = "feat2";
            requiredFeatSelection.Focus = "focus";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementNotMetIfOtherFeatsContainFeatNameAndRequiredFocusDoesNotMatch()
        {
            otherFeats.Add(new Feat());
            otherFeats.Add(new Feat());
            otherFeats[0].Name = "feat1";
            otherFeats[1].Name = "feat2";
            otherFeats[1].Foci = new[] { "other focus" };

            requiredFeatSelection.Feat = "feat2";
            requiredFeatSelection.Focus = "focus";

            var met = requiredFeatSelection.RequirementMet(otherFeats);
            Assert.That(met, Is.False);
        }
    }
}