namespace TagCloudContainer.DTO;

public record WordCloudData(
    Dictionary<string, int> Frequencies,
    Dictionary<string, int> FontSizes);