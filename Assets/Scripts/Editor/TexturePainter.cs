using System.Collections.Generic;
using UnityEngine;

namespace SlotGame.Editor
{
    /// <summary>
    /// Tiny software rasteriser used to author the game art procedurally.
    /// Everything is rendered at a supersampled resolution and downsampled on
    /// <see cref="ToTexture"/>, which gives clean anti-aliased edges without any
    /// external assets.
    /// </summary>
    internal sealed class TexturePainter
    {
        private readonly int _width;
        private readonly int _height;
        private readonly int _scale;
        private readonly Color[] _pixels;

        public TexturePainter(int width, int height, int supersample = 3)
        {
            _width = Mathf.Max(1, width);
            _height = Mathf.Max(1, height);
            _scale = Mathf.Max(1, supersample);
            _pixels = new Color[RawWidth * RawHeight];
            Clear(Color.clear);
        }

        public int Width => _width;
        public int Height => _height;
        private int RawWidth => _width * _scale;
        private int RawHeight => _height * _scale;

        public void Clear(Color color)
        {
            for (int i = 0; i < _pixels.Length; i++) _pixels[i] = color;
        }

        public void Fill(Color color) => Clear(color);

        public void FillVerticalGradient(Color bottom, Color top)
        {
            for (int y = 0; y < RawHeight; y++)
            {
                float t = RawHeight <= 1 ? 0f : (float)y / (RawHeight - 1);
                var color = Color.Lerp(bottom, top, t);
                int row = y * RawWidth;
                for (int x = 0; x < RawWidth; x++) _pixels[row + x] = color;
            }
        }

        public void FillRadial(Vector2 center, float radius, Color inner, Color outer)
        {
            if (radius <= 0f) return;
            for (int y = 0; y < RawHeight; y++)
            {
                float fy = (y + 0.5f) / _scale;
                int row = y * RawWidth;
                for (int x = 0; x < RawWidth; x++)
                {
                    float fx = (x + 0.5f) / _scale;
                    float distance = Vector2.Distance(new Vector2(fx, fy), center);
                    float t = Mathf.Clamp01(distance / radius);
                    t = t * t * (3f - 2f * t);
                    BlendRaw(x, y, Color.Lerp(inner, outer, t));
                }
            }
        }

        public void FillRect(float x, float y, float width, float height, Color color)
        {
            int x0 = Mathf.FloorToInt(x * _scale);
            int x1 = Mathf.CeilToInt((x + width) * _scale) - 1;
            int y0 = Mathf.FloorToInt(y * _scale);
            int y1 = Mathf.CeilToInt((y + height) * _scale) - 1;
            for (int py = y0; py <= y1; py++)
            {
                if (py < 0 || py >= RawHeight) continue;
                for (int px = x0; px <= x1; px++)
                {
                    if (px < 0 || px >= RawWidth) continue;
                    BlendRaw(px, py, color);
                }
            }
        }

        public void FillRoundedRect(float x, float y, float width, float height, float radius, Color color)
        {
            FillRoundedRectInternal(x, y, width, height, radius, color, null);
        }

        public void FillRoundedRectGradient(float x, float y, float width, float height, float radius, Color bottom, Color top)
        {
            FillRoundedRectInternal(x, y, width, height, radius, default, new[] { bottom, top });
        }

        private void FillRoundedRectInternal(float x, float y, float width, float height, float radius, Color solid, Color[] gradient)
        {
            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            float cx = x + halfW;
            float cy = y + halfH;
            radius = Mathf.Clamp(radius, 0f, Mathf.Min(halfW, halfH));

            int x0 = Mathf.FloorToInt(x * _scale);
            int x1 = Mathf.CeilToInt((x + width) * _scale) - 1;
            int y0 = Mathf.FloorToInt(y * _scale);
            int y1 = Mathf.CeilToInt((y + height) * _scale) - 1;

            for (int py = Mathf.Max(0, y0); py <= Mathf.Min(RawHeight - 1, y1); py++)
            {
                float fy = (py + 0.5f) / _scale;
                for (int px = Mathf.Max(0, x0); px <= Mathf.Min(RawWidth - 1, x1); px++)
                {
                    float fx = (px + 0.5f) / _scale;
                    float qx = Mathf.Abs(fx - cx) - (halfW - radius);
                    float qy = Mathf.Abs(fy - cy) - (halfH - radius);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float distance = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    if (distance > 0f) continue;

                    var color = gradient == null
                        ? solid
                        : Color.Lerp(gradient[0], gradient[1], Mathf.Clamp01((fy - y) / height));
                    BlendRaw(px, py, color);
                }
            }
        }

        public void ClearRoundedRect(float x, float y, float width, float height, float radius)
        {
            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            float cx = x + halfW;
            float cy = y + halfH;
            radius = Mathf.Clamp(radius, 0f, Mathf.Min(halfW, halfH));

            int x0 = Mathf.FloorToInt(x * _scale);
            int x1 = Mathf.CeilToInt((x + width) * _scale) - 1;
            int y0 = Mathf.FloorToInt(y * _scale);
            int y1 = Mathf.CeilToInt((y + height) * _scale) - 1;

            for (int py = Mathf.Max(0, y0); py <= Mathf.Min(RawHeight - 1, y1); py++)
            {
                float fy = (py + 0.5f) / _scale;
                for (int px = Mathf.Max(0, x0); px <= Mathf.Min(RawWidth - 1, x1); px++)
                {
                    float fx = (px + 0.5f) / _scale;
                    float qx = Mathf.Abs(fx - cx) - (halfW - radius);
                    float qy = Mathf.Abs(fy - cy) - (halfH - radius);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float distance = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    if (distance <= 0f) _pixels[py * RawWidth + px] = Color.clear;
                }
            }
        }

        public void FillCircle(Vector2 center, float radius, Color color)
        {
            FillEllipse(center, radius, radius, color);
        }

        public void FillEllipse(Vector2 center, float radiusX, float radiusY, Color color)
        {
            if (radiusX <= 0f || radiusY <= 0f) return;
            int x0 = Mathf.FloorToInt((center.x - radiusX) * _scale);
            int x1 = Mathf.CeilToInt((center.x + radiusX) * _scale);
            int y0 = Mathf.FloorToInt((center.y - radiusY) * _scale);
            int y1 = Mathf.CeilToInt((center.y + radiusY) * _scale);
            float invX = 1f / radiusX;
            float invY = 1f / radiusY;

            for (int py = Mathf.Max(0, y0); py <= Mathf.Min(RawHeight - 1, y1); py++)
            {
                float fy = (py + 0.5f) / _scale - center.y;
                float ny = fy * invY;
                for (int px = Mathf.Max(0, x0); px <= Mathf.Min(RawWidth - 1, x1); px++)
                {
                    float fx = (px + 0.5f) / _scale - center.x;
                    float nx = fx * invX;
                    if (nx * nx + ny * ny <= 1f) BlendRaw(px, py, color);
                }
            }
        }

        public void FillPolygon(IReadOnlyList<Vector2> points, Color color)
        {
            if (points == null || points.Count < 3) return;

            float minY = points[0].y;
            float maxY = points[0].y;
            for (int i = 1; i < points.Count; i++)
            {
                minY = Mathf.Min(minY, points[i].y);
                maxY = Mathf.Max(maxY, points[i].y);
            }

            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY * _scale));
            int y1 = Mathf.Min(RawHeight - 1, Mathf.CeilToInt(maxY * _scale));
            var crossings = new List<float>(8);

            for (int py = y0; py <= y1; py++)
            {
                float fy = (py + 0.5f) / _scale;
                crossings.Clear();

                for (int i = 0; i < points.Count; i++)
                {
                    var a = points[i];
                    var b = points[(i + 1) % points.Count];
                    if ((a.y <= fy && b.y > fy) || (b.y <= fy && a.y > fy))
                    {
                        float t = (fy - a.y) / (b.y - a.y);
                        crossings.Add(a.x + t * (b.x - a.x));
                    }
                }

                crossings.Sort();
                for (int i = 0; i + 1 < crossings.Count; i += 2)
                {
                    int px0 = Mathf.Max(0, Mathf.CeilToInt(crossings[i] * _scale - 0.5f));
                    int px1 = Mathf.Min(RawWidth - 1, Mathf.FloorToInt(crossings[i + 1] * _scale - 0.5f));
                    for (int px = px0; px <= px1; px++) BlendRaw(px, py, color);
                }
            }
        }

        public void DrawLine(Vector2 a, Vector2 b, float thickness, Color color)
        {
            float half = Mathf.Max(0.5f, thickness * 0.5f);
            int x0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - half) * _scale);
            int x1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + half) * _scale);
            int y0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - half) * _scale);
            int y1 = Mathf.CeilToInt((Mathf.Max(a.y, b.y) + half) * _scale);

            var ab = b - a;
            float lengthSquared = ab.sqrMagnitude;

            for (int py = Mathf.Max(0, y0); py <= Mathf.Min(RawHeight - 1, y1); py++)
            {
                float fy = (py + 0.5f) / _scale;
                for (int px = Mathf.Max(0, x0); px <= Mathf.Min(RawWidth - 1, x1); px++)
                {
                    float fx = (px + 0.5f) / _scale;
                    var p = new Vector2(fx, fy);
                    float t = lengthSquared <= 0.0001f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSquared);
                    var closest = a + ab * t;
                    if ((p - closest).sqrMagnitude <= half * half) BlendRaw(px, py, color);
                }
            }
        }

        public Texture2D ToTexture()
        {
            var texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false);
            var output = new Color[_width * _height];
            int samples = _scale * _scale;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    float sumA = 0f, sumR = 0f, sumG = 0f, sumB = 0f;
                    for (int sy = 0; sy < _scale; sy++)
                    {
                        int row = (y * _scale + sy) * RawWidth + x * _scale;
                        for (int sx = 0; sx < _scale; sx++)
                        {
                            var c = _pixels[row + sx];
                            sumA += c.a;
                            sumR += c.r * c.a;
                            sumG += c.g * c.a;
                            sumB += c.b * c.a;
                        }
                    }

                    float alpha = sumA / samples;
                    output[y * _width + x] = alpha <= 0.0001f
                        ? Color.clear
                        : new Color(sumR / sumA, sumG / sumA, sumB / sumA, alpha);
                }
            }

            texture.SetPixels(output);
            texture.Apply(false, false);
            return texture;
        }

        private void BlendRaw(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= RawWidth || y >= RawHeight || color.a <= 0f) return;

            int index = y * RawWidth + x;
            var destination = _pixels[index];
            float alpha = color.a + destination.a * (1f - color.a);
            if (alpha <= 0.0001f)
            {
                _pixels[index] = Color.clear;
                return;
            }

            float inverse = 1f / alpha;
            _pixels[index] = new Color(
                (color.r * color.a + destination.r * destination.a * (1f - color.a)) * inverse,
                (color.g * color.a + destination.g * destination.a * (1f - color.a)) * inverse,
                (color.b * color.a + destination.b * destination.a * (1f - color.a)) * inverse,
                alpha);
        }
    }
}
