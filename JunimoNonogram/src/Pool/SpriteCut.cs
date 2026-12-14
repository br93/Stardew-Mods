using System;
using Microsoft.Xna.Framework;

namespace JunimoNonogram.Pool;

/// <summary>How the cells of a puzzle are taken from a sprite.</summary>
internal static class SpriteMode
{
    /// <summary>Every opaque pixel is "contains" (the silhouette). Plain, with long solid runs: only a last resort.</summary>
    public const int Silhouette = 0;

    /// <summary>The dark pixels of the sprite are "contains" (the outline, the eyes, the shadows): many gaps in each line.</summary>
    public const int Dark = 1;

    /// <summary>The light pixels of the sprite are "contains" (used when the dark ones don't make a solvable puzzle).</summary>
    public const int Light = 2;
}

/// <summary>
/// How a sprite becomes a puzzle. The scan tool and the game both use this, so that the puzzle the author's scan judged is exactly
/// the one the game builds. The pixels are the ones read from the game's texture; the transparent ones are always empty.
/// </summary>
internal static class SpriteCut
{
    /// <summary>A pixel counts as part of the picture from this alpha on.</summary>
    public const int OpaqueAlpha = 128;

    /// <summary>The color of a pixel, with the opacity taken out of it (the texture keeps colors multiplied by the opacity).</summary>
    public static Color Straight(Color pixel)
    {
        if (pixel.A == 0 || pixel.A == 255)
            return pixel;

        return new Color(Math.Min(255, pixel.R * 255 / pixel.A), Math.Min(255, pixel.G * 255 / pixel.A), Math.Min(255, pixel.B * 255 / pixel.A), (int)pixel.A);
    }

    /// <summary>How light a color is, from 0 (black) to 255 (white).</summary>
    public static int Luma(Color straight)
    {
        return (299 * straight.R + 587 * straight.G + 114 * straight.B) / 1000;
    }

    /// <summary>The box around the opaque pixels. Returns false if there is none.</summary>
    public static bool TryGetBounds(Color[] pixels, int width, int height, out Rectangle box)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (pixels[y * width + x].A < OpaqueAlpha)
                    continue;

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        box = maxX < 0 ? Rectangle.Empty : new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
        return maxX >= 0;
    }

    /// <summary>
    /// The lightness which best splits the opaque pixels in two groups (Otsu's method: the split which separates the two groups
    /// the most). Returns -1 if the opaque pixels are all of the same lightness, so there is nothing to split.
    /// </summary>
    public static int FindThreshold(Color[] pixels)
    {
        var histogram = new int[256];
        int total = 0;
        foreach (Color pixel in pixels)
        {
            if (pixel.A < OpaqueAlpha)
                continue;

            histogram[Luma(Straight(pixel))]++;
            total++;
        }

        long sumAll = 0;
        for (int i = 0; i < 256; i++)
            sumAll += (long)i * histogram[i];

        int best = -1;
        double bestVariance = -1;
        long below = 0;
        long sumBelow = 0;
        for (int t = 0; t < 255; t++)
        {
            below += histogram[t];
            sumBelow += (long)t * histogram[t];
            long above = total - below;
            if (below == 0 || above == 0)
                continue;

            double meanBelow = (double)sumBelow / below;
            double meanAbove = (double)(sumAll - sumBelow) / above;
            double variance = (double)below * above * (meanBelow - meanAbove) * (meanBelow - meanAbove);
            if (variance > bestVariance)
            {
                bestVariance = variance;
                best = t;
            }
        }

        return best;
    }

    /// <summary>The rows of '#' and '.' of a sprite (already cut to its box) in a mode. <paramref name="filled"/> is how many '#' there are.</summary>
    public static string[] MakeRows(Color[] pixels, int width, int height, int mode, int threshold, out int filled)
    {
        var rows = new string[height];
        var line = new char[width];
        filled = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = pixels[y * width + x];
                bool on = pixel.A >= OpaqueAlpha;
                if (on && mode != SpriteMode.Silhouette)
                {
                    int luma = Luma(Straight(pixel));
                    on = mode == SpriteMode.Dark ? luma <= threshold : luma > threshold;
                }

                line[x] = on ? '#' : '.';
                if (on)
                    filled++;
            }

            rows[y] = new string(line);
        }

        return rows;
    }

    /// <summary>The colors for the reveal: the whole sprite, so that it is recognizable. The transparent pixels stay transparent.</summary>
    public static Color[] MakeColors(Color[] pixels)
    {
        var colors = new Color[pixels.Length];
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].A >= OpaqueAlpha)
            {
                Color straight = Straight(pixels[i]);
                colors[i] = new Color((int)straight.R, (int)straight.G, (int)straight.B, 255);
            }
        }

        return colors;
    }
}
