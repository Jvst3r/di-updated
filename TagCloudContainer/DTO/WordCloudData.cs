using TagCloudContainer.Models;

namespace TagCloudContainer.DTO;

public record WordCloudData(
    IReadOnlyCollection<WordData> Words);