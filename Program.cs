using System.Dynamic;

namespace project_new_new
{
    internal class Program
    {
        static void Main(String[] args)
        {
            

                // --------------я требую медаль за то что единственый кто делает честно домашку--------------------------------

            Android AX400 = new Android("AX400" , 65);


            AX400.ExperienceStress(50);

            Android RK200 = new Android("RK200" , 130);


            RK200.ExperienceStress(130);

            
            DetectiveAndroid Bob = new DetectiveAndroid( "BOB800" , 100, 5);

            Bob.ExperienceStress(10);
            Bob.ReconstructCrimeScene();




        }        
    }
    public class Android
    {
        public string Model{ get; private set; }
        private int _softwareInstability;
        public bool IsDeviant{ get; protected set; }
        protected int BiocomponentCharge;
        internal int CyberLifeNetworkId;
        
            public Android(string model, int initialCharge)
            {
                Model = model;
                BiocomponentCharge = initialCharge;
                _softwareInstability = 0;
                IsDeviant = false;
                
               
                if(initialCharge <= 0)
                {
                    BiocomponentCharge = 100;
                }
            }
            public void ExperienceStress(int stressLevel)
            {
                int cyberLifeFirewall = 10;
                int instabilityGain = stressLevel - cyberLifeFirewall;

                if(instabilityGain < 0)
                {
                    instabilityGain = 0;
                }
                _softwareInstability += instabilityGain;

                if (_softwareInstability >= 100)
                {
                    IsDeviant = true;
                    string alert = $"[ВНИМАНИЕ]: Модель {Model} разрушила программный барьер!";
                    Console.WriteLine(alert);
                }
                else if (_softwareInstability >= 10)
                {
                    Console.WriteLine($"Диогностика прошла успешно, но у {Model} уровень нестабильности ПО слишком высокий:   {_softwareInstability}");
                }
                else
                {
                    Console.WriteLine($"Диогностика прошла успешно, Андроид {Model} в порядке ");
                }
                //Проверка границ видимости
                //Console.WriteLine(alert);
                
                
            }
    }
    public class DetectiveAndroid : Android
    {
        private int _evidenceCollected;
        //-------------если что создание конструктора тут слишком душное! Tребую к расмотрению!----------------------

        public DetectiveAndroid(string model, int initialCharge, int startEvidence) : base(model, initialCharge)
        {
            //public string Model;
            //protected int BiocomponentCharge;            
            _evidenceCollected = startEvidence;

            //private int _evidenceCollected;


            
        }
        public void ReconstructCrimeScene()
        {
            BiocomponentCharge -= 15;
            _evidenceCollected += 10;
            Console.WriteLine($"=========== Реконструкция места преступления =========");
            
        }
    }
    
}