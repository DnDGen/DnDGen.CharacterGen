using DnDGen.CharacterGen.Alignments;
using DnDGen.CharacterGen.Alignments.Randomizers;
using Moq;
using NUnit.Framework;
using System.Linq;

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
            var alignment = new Alignment("lawfulness1 goodness1");
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns([alignment]);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EqualTo(new[] { alignment }));
        }

        [Test]
        public void GeneratePrototypes_TwoPrototypes_WhenRandomizerHasTwoPossibleAlignments()
        {
            var alignments = new[]
            {
                new Alignment("lawfulness1 goodness1"),
                new Alignment("lawfulness2 goodness2"),
            };
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(alignments);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EquivalentTo(alignments));
        }

        [Test]
        public void GeneratePrototypes_ManyPrototypes_WhenRandomizerHasManyPossibleAlignments()
        {
            var alignments = Enumerable.Range(1, 10)
                .Select(i => new Alignment($"lawfulness{i} goodness{i}"))
                .ToArray();
            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(alignments);

            var prototypes = alignmentGenerator.GeneratePrototypes(mockAlignmentRandomizer.Object);
            Assert.That(prototypes, Is.EquivalentTo(alignments));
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