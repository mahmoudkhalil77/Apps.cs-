using System;
using System.Security.Claims;
namespace Name
{
    class Clsculc
    {
        private float _Result=0;
        private float _LastNum=0;
        private string _LastOP="Clear";
        private bool _valid(float num)
        {
            return (num<=0);
        }

        public void Add(float n)
        {
            _LastNum=n;
            _LastOP="Adding";
            _Result+=n;
        }
        public void sub(float n)
        {
            _LastNum=n;
            _LastOP="Subtraction";
            _Result-=n;
        }
        public bool Divide(float n)
        {
            bool flag=true;
            _LastOP="Dividing";
            if (_valid(n))
            {
               _LastNum=n; 
            
            _Result/=1;
            flag=false;
        }else
            {
              _LastNum=n; 
                 _Result/=n;
            }
            return flag;
        }
        public void Multiple(float n)
        {
            _LastNum=n;
            _LastOP="Multiplying";
            _Result*=n;
        }
        public float Result()
        {
            return _Result;
        }
        public void clear()
        {
            _LastNum=0;
            _LastOP="Clear";
            _Result=0;

        }
        public void print()
        {
            Console.WriteLine("Result After {0} {1} is : {2} " , _LastOP ,_LastNum,_Result );
        }        
    }
    
    internal class Program
    {
        static void Main(string [] args)
        {
         Clsculc Culc=new Clsculc();
         Culc.clear();

         Culc.Add(10);
         Culc.print();
         
         Culc.Add(100);
         Culc.print();
         Culc.sub(20);
         Culc.print();

         Culc.Multiple(2);
         Culc.print();

         Culc.Divide(9);
         Culc.print();

        }
    }
}
