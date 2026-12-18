using TagCloudContainer.Models;

namespace TagCloudContainer.DTO;

//Антоний привет! Короче дописывая коммит подумал - может этот дто не так уж и нужен,
//раз я постоянно прокидываю IEnumerable от WordData, но пусть он тут будет на всякий случай,
//как артефакт моих размышлений и вдлруг я найду ему применение
public record WordCloudData(
    IReadOnlyCollection<WordData> Words);