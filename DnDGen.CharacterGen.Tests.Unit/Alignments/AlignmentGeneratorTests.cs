using DnDGen.CharacterGen.Alignments;
using DnDGen.CharacterGen.Alignments.Randomizers;
using Moq;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Alignments
{
    [TestFixture]
    public class AlignmentGeneratorTests
    {
        private IAlignmentGenerator alignmentGenerator;
        private Mock<IAlignmentRandomizer> mockAlignmentRandomizer;
        private Alignment prototype;

        [SetUp]
        public void Setup()
        {
            alignmentGenerator = new AlignmentGenerator();

            mockAlignmentRandomizer = new Mock<IAlignmentRandomizer>();
            prototype = new Alignment("prototype alignment");
        }

        [Test]
        public void GeneratePrototype()
        {
            mockAlignmentRandomizer.Setup(r => r.Randomize()).Returns(prototype);

            var generatedPrototype = alignmentGenerator.GeneratePrototype(mockAlignmentRandomizer.Object);
            Assert.That(prototype, Is.EqualTo(generatedPrototype));
        }

        [Test]
        public void GeneratePrototypes_NoPrototypes_WhenRandomizerHasNoPossibleAlignments()
        {
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns([]);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.Empty);
        }

        [Test]
        public void GeneratePrototypes_OnePrototype_WhenRandomizerHasOnePossibleAlignment()
        {
            var lawfulGood = new Alignment(AlignmentConstants.LawfulGood);
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns([lawfulGood]);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EqualTo(new[] { lawfulGood }));
        }

        [Test]
        public void GeneratePrototypes_TwoPrototypes_WhenRandomizerHasTwoPossibleAlignments()
        {
            var lawfulGood = new Alignment(AlignmentConstants.LawfulGood);
            var chaoticEvil = new Alignment(AlignmentConstants.ChaoticEvil);
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns([lawfulGood, chaoticEvil]);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EqualTo(new[] { lawfulGood, chaoticEvil }));
        }

        [Test]
        public void GeneratePrototypes_EveryPossibleAlignment_WhenRandomizerHasMany()
        {
            var alignments = new[]
            {
                new Alignment(AlignmentConstants.LawfulGood),
                new Alignment(AlignmentConstants.NeutralGood),
                new Alignment(AlignmentConstants.ChaoticGood),
                new Alignment(AlignmentConstants.LawfulNeutral),
                new Alignment(AlignmentConstants.TrueNeutral),
                new Alignment(AlignmentConstants.ChaoticNeutral),
                new Alignment(AlignmentConstants.LawfulEvil),
                new Alignment(AlignmentConstants.NeutralEvil),
                new Alignment(AlignmentConstants.ChaoticEvil),
            };
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(alignments);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EqualTo(alignments));
        }

        [Test]
        public void GenerateAlignment()
        {
            var generatedAlignment = alignmentGenerator.GenerateWith(prototype);
            Assert.That(generatedAlignment, Is.EqualTo(prototype));
            Assert.That(generatedAlignment.Full, Is.EqualTo("prototype alignment"));
        }
    }
}