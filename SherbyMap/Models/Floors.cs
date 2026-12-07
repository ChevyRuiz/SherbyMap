using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Models
{
    public class Floors
    {
        public int currentFloor { get; set; }

        public int floorWithChemin = 1;
        public int[] floors { get; } = { 1, 2, 3};
        public String[] floorFileNames { get; } = { "floor1.jpg", "floor2.png", "floor3.png" };
    }
}
