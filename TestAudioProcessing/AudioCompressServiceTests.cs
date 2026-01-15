using System.Text;
using AudioProcessing.API.Services.Audio;
using Microsoft.AspNetCore.Http;
using Moq;

namespace TestAudioProcessing
{
    [TestFixture]
    public class AudioCompressServiceTests
    {
        private Mock<IAudioTranscoder> _transcoderMock;
        private AudioCompressService _service;

        public AudioCompressServiceTests(Mock<IAudioTranscoder> transcoderMock, AudioCompressService service)
        {
            _transcoderMock = transcoderMock;
            _service = service;
        }

        [SetUp]
        public void SetUp()
        {
            _transcoderMock = new Mock<IAudioTranscoder>();
            _service = new AudioCompressService(_transcoderMock.Object);
        }

        [Test]
        public void CompressToAac_NullFile_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(async () => await _service.CompressToAac(null!));
        }

        [Test]
        public void CompressToAac_EmptyFile_ThrowsArgumentException()
        {
            var emptyStream = new MemoryStream();
            var emptyFile = new FormFile(emptyStream, 0, 0, "audio", "test.mp3")
            {
                Headers = new HeaderDictionary()
            };

            Assert.ThrowsAsync<ArgumentException>(async () => await _service.CompressToAac(emptyFile));
        }

        [Test]
        public void CompressToAac_InvalidExtension_ThrowsArgumentException()
        {
            var bytes = Encoding.UTF8.GetBytes("fake audio data");
            var stream = new MemoryStream(bytes);
            var invalidFile = new FormFile(stream, 0, bytes.Length, "audio", "test.txt")
            {
                Headers = new HeaderDictionary()
            };

            Assert.ThrowsAsync<ArgumentException>(async () => await _service.CompressToAac(invalidFile));
        }

        [Test]
        public async Task CompressToAac_ValidMp3File_ReturnsCorrectAacFormFile()
        {
            // Arrange
            var inputBytes = Encoding.UTF8.GetBytes("MP3 audio data");
            var inputStream = new MemoryStream(inputBytes);
            var inputFile = new FormFile(inputStream, 0, inputBytes.Length, "audio", "song.mp3")
            {
                Headers = new HeaderDictionary()
            };

            SetupTranscoderMock();

            // Act
            var result = await _service.CompressToAac(inputFile);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ContentType, Is.EqualTo("audio/aac"));
            Assert.That(result.Length, Is.GreaterThan(0));
            Assert.That(result.FileName, Does.EndWith(".aac"));
            Assert.That(result.FileName, Does.Contain("song_"));
            Assert.That(result.Headers, Is.SameAs(inputFile.Headers));

            _transcoderMock.Verify(t => t.TranscodeToAacAsync(It.IsAny<Stream>(), It.IsAny<Stream>()), Times.Once);
        }

        private void SetupTranscoderMock()
        {
            _transcoderMock
                .Setup(t => t.TranscodeToAacAsync(It.IsAny<Stream>(), It.IsAny<Stream>()))
                .Returns(Task.CompletedTask);
        }
    }
}
