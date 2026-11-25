namespace MohawkGame2D
{
    public class Game
    {
        
        public void Setup()
        {
            Window.SetSize(800, 600);
        }

        
        public void Update()
        {
          Window.ClearBackground(173, 216, 230);
            Draw.FillColor = new Color(50, 205, 50);
            Draw.Rectangle(0, 550,800, 95);
        }
    }

}
