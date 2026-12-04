using System.Data.Common;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {

        Texture2D a chibi1;
        Texture2D a chibi2;
        Texture2D a chibi3;
        Texture2D a chibi4;
        Vector2 achibiPosition = new Vector2(100, 400);


        Vector2 position = new Vector2(150, 550);

        public void Setup()
        {
            Window.SetSize(800, 600);


            a chibi1 = Graphics.LoadTexture("Assets/a chibi1.png");
            a chibi2 = Graphics.LoadTexture("Assets/a chibi2.png");
            a chibi3 = Graphics.LoadTexture("Assets/a chibi3.png");
            a chibi4 = Graphics.LoadTexture("Assets/a chibi4.png");
          

        }


        public void Update()
        {
          Window.ClearBackground(173, 216, 230);


            Draw.FillColor = new Color(50, 205, 50);
            Draw.Rectangle(0, 550, 800, 95);

            Draw.FillColor = new Color(255, 255, 255);
            Draw.Ellipse(155, 100, 100, 50);
            Draw.Ellipse(250, 215 , 100, 50);
            Draw.Ellipse(100, 215, 100, 50);

            Graphics.Draw(a chibi1, achibiPosition);



            Draw.SetFillColor(Color.Red);

            Vector2 input = new Vector2(0, 0);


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

            position += input * 70f * Time.DeltaTime;

            Draw.Circle(position, 20);


        }
    }

}
