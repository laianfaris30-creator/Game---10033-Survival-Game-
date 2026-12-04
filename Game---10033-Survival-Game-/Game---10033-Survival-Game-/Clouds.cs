
using MohawkGame2D;

namespace MohawkGame2D
{
    public class Clouds
    {



        public void Setup()
        {



        }


        public void Update()
        {

            Draw.FillColor = new Color(255, 255, 255);
            Draw.Ellipse(150, 100, 100, 50);
            Draw.Ellipse(200, 300, 100, 50);
        }


    }
}
