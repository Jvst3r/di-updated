using FractalPainting.Application.Fractals;

namespace FractalPainting.Infrastructure.Common;

public interface IDragonPainterFactory
{
    DragonPainter Create(DragonSettings settings);
}

public class DragonPainterFactory : IDragonPainterFactory
{
    public DragonPainter Create(DragonSettings settings)
    {
        
    }
}