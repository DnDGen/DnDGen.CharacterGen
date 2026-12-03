using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class SkillDataSelectionTests
    {
        private SkillDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new SkillDataSelection();
        }

        [Test]
        public void SkillDataSelectionIsInitialized()
        {
            Assert.That(selection.BaseStatName, Is.Empty);
            Assert.That(selection.SkillName, Is.Empty);
            Assert.That(selection.RandomFociQuantity, Is.Zero);
            Assert.That(selection.Focus, Is.Empty);
        }

        [Test]
        public void SectionCountIs4()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(4));
        }

        [TestCase(0, "")]
        [TestCase(1, "")]
        [TestCase(2, "")]
        [TestCase(SkillConstants.Foci.QuantityOfAll, "")]
        [TestCase(0, "focus 1")]
        public void Map_FromString_ReturnsSelection(int randomFociQuantity, string focus)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.SkillSelectionData.BaseStatName] = "stat 1";
            data[DataIndexConstants.SkillSelectionData.SkillName] = "skill 1";
            data[DataIndexConstants.SkillSelectionData.RandomFociQuantity] = randomFociQuantity.ToString();
            data[DataIndexConstants.SkillSelectionData.Focus] = focus;

            var newSelection = SkillDataSelection.Map(data);
            Assert.That(newSelection.BaseStatName, Is.EqualTo("stat 1"));
            Assert.That(newSelection.SkillName, Is.EqualTo("skill 1"));
            Assert.That(newSelection.RandomFociQuantity, Is.EqualTo(randomFociQuantity));
            Assert.That(newSelection.Focus, Is.EqualTo(focus));
        }

        [TestCase(0, "")]
        [TestCase(1, "")]
        [TestCase(2, "")]
        [TestCase(SkillConstants.Foci.QuantityOfAll, "")]
        [TestCase(0, "focus 1")]
        public void Map_FromSelection_ReturnsString(int randomFociQuantity, string focus)
        {
            var newSelection = new SkillDataSelection
            {
                BaseStatName = "stat 1",
                SkillName = "skill 1",
                RandomFociQuantity = randomFociQuantity,
                Focus = focus,
            };

            var data = SkillDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "stat 1", "skill 1", randomFociQuantity.ToString(), focus }));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.SkillSelectionData.BaseStatName] = "stat 1";
            data[DataIndexConstants.SkillSelectionData.SkillName] = "skill 1";
            data[DataIndexConstants.SkillSelectionData.RandomFociQuantity] = "0";
            data[DataIndexConstants.SkillSelectionData.Focus] = "focus 1";

            var newSelection = selection.MapTo(data);
            Assert.That(newSelection.BaseStatName, Is.EqualTo("stat 1"));
            Assert.That(newSelection.SkillName, Is.EqualTo("skill 1"));
            Assert.That(newSelection.RandomFociQuantity, Is.Zero);
            Assert.That(newSelection.Focus, Is.EqualTo("focus 1"));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = new SkillDataSelection
            {
                BaseStatName = "stat 1",
                SkillName = "skill 1",
                RandomFociQuantity = 2,
            };

            var data = selection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "stat 1", "skill 1", "2", string.Empty }));
        }

        [TestCase("skill", "", "skill", "", true)]
        [TestCase("skill", "focus", "skill", "focus", true)]
        [TestCase("skill", "", "skill", "focus", false)]
        [TestCase("skill", "focus", "skill", "", false)]
        [TestCase("skill", "", "other skill", "", false)]
        [TestCase("skill", "focus", "other skill", "focus", false)]
        [TestCase("skill", "focus", "skill", "other focus", false)]
        public void SkillDataSelectionEqualsSkill(string selectionName, string selectionFocus, string skillName, string skillFocus, bool shouldEqual)
        {
            selection.Focus = selectionFocus;
            selection.SkillName = selectionName;

            var stat = new Ability("stat name");
            var skill = new Skill(skillName, stat, 0, skillFocus);

            var isEqual = selection.IsEqualTo(skill);
            Assert.That(isEqual, Is.EqualTo(shouldEqual));
        }

        [Test]
        public void IfRandomFociQuantityIsPositive_ThrowExceptionWhenTestingEqualToSkill()
        {
            selection.RandomFociQuantity = 1;
            selection.SkillName = "skill";

            var stat = new Ability("stat name");
            var skill = new Skill("skill", stat, 0);

            Assert.That(() => selection.IsEqualTo(skill), Throws.InvalidOperationException.With.Message.EqualTo("Cannot test equality of a skill selection while random foci quantity is positive"));
        }

        [TestCase("skill", "", "skill", "", true)]
        [TestCase("skill", "focus", "skill", "focus", true)]
        [TestCase("skill", "", "skill", "focus", false)]
        [TestCase("skill", "focus", "skill", "", false)]
        [TestCase("skill", "", "other skill", "", false)]
        [TestCase("skill", "focus", "other skill", "focus", false)]
        [TestCase("skill", "focus", "skill", "other focus", false)]
        public void SkillDataSelectionEqualsSkillDataSelection(string selectionName, string selectionFocus, string otherName, string otherFocus, bool shouldEqual)
        {
            selection.Focus = selectionFocus;
            selection.SkillName = selectionName;

            var otherSelection = new SkillDataSelection
            {
                SkillName = otherName,
                Focus = otherFocus,
            };

            var isEqual = selection.IsEqualTo(otherSelection);
            Assert.That(isEqual, Is.EqualTo(shouldEqual));
        }

        [TestCase(1, 0)]
        [TestCase(0, 1)]
        [TestCase(1, 1)]
        public void IfRandomFociQuantityIsPositive_ThrowExceptionWhenTestingEqualToSkillDataSelection(int selectionQuantity, int otherSelectionQuantity)
        {
            selection.SkillName = "skill";
            selection.RandomFociQuantity = selectionQuantity;

            var otherSelection = new SkillDataSelection
            {
                SkillName = "skill",
                RandomFociQuantity = otherSelectionQuantity,
            };

            Assert.That(() => selection.IsEqualTo(otherSelection), Throws.InvalidOperationException.With.Message.EqualTo("Cannot test equality of a skill selection while random foci quantity is positive"));
        }
    }
}
