using UnityEngine;

public static class PrototypeSprites
{
    private static Sprite squareSprite;
    private static Sprite circleSprite;
    private static Sprite hexSprite;

    public static Sprite Square
    {
        get
        {
            if (squareSprite == null)
            {
                Texture2D texture = new Texture2D(1, 1);
                texture.name = "Prototype Square";
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                squareSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }

            return squareSprite;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circleSprite == null)
            {
                const int size = 64;
                Texture2D texture = new Texture2D(size, size);
                texture.name = "Prototype Circle";

                Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
                float radius = size * 0.46f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x, y), center);
                        Color pixel = distance <= radius ? Color.white : new Color(1f, 1f, 1f, 0f);
                        texture.SetPixel(x, y, pixel);
                    }
                }

                texture.Apply();
                circleSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }

            return circleSprite;
        }
    }

    public static Sprite Hex
    {
        get
        {
            if (hexSprite == null)
            {
                const int size = 128;
                Texture2D texture = new Texture2D(size, size);
                texture.name = "Prototype Hex";

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float nx = ((x + 0.5f) / size) * 2f - 1f;
                        float ny = ((y + 0.5f) / size) * 2f - 1f;

                        // Pointy-top hexagon: |x| <= sqrt(3)/2 and |x| + sqrt(3)|y| <= sqrt(3).
                        bool inside = Mathf.Abs(nx) <= 0.866f
                            && Mathf.Abs(nx) + 1.732f * Mathf.Abs(ny) <= 1.732f;

                        texture.SetPixel(x, y, inside ? Color.white : new Color(1f, 1f, 1f, 0f));
                    }
                }

                texture.Apply();
                hexSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }

            return hexSprite;
        }
    }
}
