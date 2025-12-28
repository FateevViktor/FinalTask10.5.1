using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FinalTask10._5._1
{
    public class Worker1: IWorker
    {
        ILogger Logger { get; }
        ICalculation Calculation { get; }

        int x1, x2, y;
        public Worker1(ILogger logger, ICalculation calculation)
        {
            Logger = logger;
            Calculation = calculation;
        }

        public void FillData()
        {
            Logger.Event("Перед вами последняя модель калькулятора.");
            Logger.Event("Пока единственная функция у него - это операция сложения целых чисел.");
            Logger.Event("Введите последовательно два целых числа, а я для вас их сложу.");
            Logger.Event("Введите первое число:");
            x1 = FillNumber();
            Logger.Event("Введите второе число:");
            x2 = FillNumber();
        }

        public void Summ()
        {
            y = Calculation.Summation(x1,x2);
            Logger.Event("Сумма ваших чисел равна: " + y.ToString());
        }
        int FillNumber()
        {
            bool check;
            int x=0;
            do
            {
                check = false;

                try
                {
                    x = Convert.ToInt32(Console.ReadLine());
                }

                catch (FormatException exc)
                {
                    Logger.Error("Возникла ошибка:");
                    Logger.Error("Необходимо ввести целое число, давайте попробуем еще раз.");
                    Logger.Error(exc.Message);

                    check = true;
                }
                catch
                {
                    Logger.Error("Возникла непредвиденная ошибка:");
                }

                finally
                {
                }
            } while (check);
            return x;
        }
    }    
}
