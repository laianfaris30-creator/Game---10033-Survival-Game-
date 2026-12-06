using MohawkGame2D;
using System.Numerics;

namespace MohawkGame2D
{
    public class Clouds
    {
        Texture2D spritsheetchibi;

        int spritIndex = 0;
        public Vector2 position = new Vector2(100, 470);

        Vector2 input = new Vector2(0, 0);

        float animationTimer = 0;
        float animationSpeed = 0.08f;

        public void Setup()
        {
            spritsheetchibi = Graphics.LoadTexture("Assets/spritsheetchibi.gif");
        }


        public void Update()
        {
            input = new Vector2(0, 0);

            // Keyboard controls
            if (Input.IsKeyboardKeyDown(KeyboardKey.A))
            {
                input.X = -1;
            }
            if (Input.IsKeyboardKeyDown(KeyboardKey.D))
            {
                input.X = 1;
            }
            if (Input.IsKeyboardKeyDown(KeyboardKey.W))
            {
                input.Y = -1;
            }
            if (Input.IsKeyboardKeyDown(KeyboardKey.S))
            {
                input.Y = 1;
            }

            
            position += input * 50f * Time.DeltaTime;

            Vector2 size = new Vector2(80, 80);

            if (input.Length() > 0)
            {
                animationTimer += Time.DeltaTime;

                if (animationTimer >= animationSpeed)
                {
                    spritIndex++;

                    if (spritIndex >= 4)
                    {
                        spritIndex = 0;
                    }

                    animationTimer = 0;
                }
            }
            else
            {
                spritIndex = 0;
                animationTimer = 0;
            }

            Vector2 subsetOrigin = new Vector2(spritIndex * 73, 0);
            Graphics.DrawSubset(spritsheetchibi, position, subsetOrigin, size);
        }

    }


    }
}
