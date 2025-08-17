using DEMO.Interface_Example_01;
using DEMO.interface_example_02;

namespace DEMO
{
    internal class Program
    {
        #region example 01
        //public static void PrintSeries(ISeries series)
        //{
            //if (series is not null)
        //    {
        //        for (int i = 1; i <= 5; i++)
        //        {
        //            Console.WriteLine(series.Current);
        //            series.GetNext();

        //        }
        //        series.Reset();
        //    }
        //    else return;
        //}
        #endregion
        static void Main(string[] args)
        {
            #region example 01
            //TypeA typeaobj=new TypeA();
            //PrintSeries(typeaobj);

            //TypeB typebobj = new TypeB();
            //PrintSeries(typebobj);
            #endregion

            #region example 02

            Car carobj = new Car();
            carobj.speed = 100;
            carobj.Backward();
            carobj.Forward();
            carobj.Left();
            carobj.Right();

            AirPlain airpalinobj = new AirPlain();
            airpalinobj.speed = 1100;
            airpalinobj.Backward();
            airpalinobj.Forward();
            airpalinobj.Left();
            airpalinobj.Right();

            #endregion


        }
    }
}
