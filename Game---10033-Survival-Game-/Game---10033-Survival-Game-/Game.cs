using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {

        Texture2D spritsheetchibi;

        int spritIndex = 0;
        public Vector2 position = new Vector2(100, 470);

        Vector2 input = new Vector2(0, 0);

        float animationTimer = 0;
        float animationSpeed = 0.08f;


        public void Setup()
        {
            Window.SetSize(800, 600);

            spritsheetchibi = Graphics.LoadTexture("Assets/spritsheetchibi.gif");

        }

        public void Update()
        {
            Window.ClearBackground(173, 216, 230);

            input = new Vector2(0, 0);

            // Grass
            Draw.FillColor = new Color(50, 205, 50);
            Draw.Rectangle(0, 550, 800, 95);

            // Clouds
            Draw.FillColor = new Color(255, 255, 255);
            Draw.Ellipse(155, 100, 100, 50);
            Draw.Ellipse(250, 215, 100, 50);
            Draw.Ellipse(100, 215, 100, 50);

            // Reset movement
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

            // Move character
            position += input * 50f * Time.DeltaTime;

            // Sprite size
            Vector2 size = new Vector2(80, 80);

            // Animate only when moving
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

            // Select sprite frame
            Vector2 subsetOrigin = new Vector2(spritIndex * 73, 0);


            // Draw character at moving position
            Graphics.DrawSubset(spritsheetchibi, position, subsetOrigin, size);


            // enemies 


        }

    }
}