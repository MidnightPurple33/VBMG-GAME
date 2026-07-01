using Vbmg.InSet.Core;

namespace Vbmg.InSet.Gameplay
{
    public sealed class VisitorCaseFactory
    {
        readonly DeterministicRandom random;
        int index;
        static readonly string[] Names={"Гражданин 7","Курьер Стекломоя","Поставщик лопат","Сотрудник Купола","Deleted Account","Носитель ДИБО","Инспектор","Апостол"};
        public VisitorCaseFactory(string seed){random=new DeterministicRandom(seed);}
        public VisitorCase Next()
        {
            index++;
            return new VisitorCase{
                VisitorId=$"visitor-{index:000}", DisplayName=Names[random.Range(0,Names.Length)], DocumentId=$"doc-{index:000}",
                DocumentValid=random.Range(0,100)>=18, HasCompleteSet=random.Range(0,100)>=22, HasKey=random.Range(0,100)>=28,
                IsDibo=random.Range(0,100)<16, CarriesSotka=random.Range(0,100)<35, RedDocument=random.Range(0,100)<30,
                EmitsPostuk=random.Range(0,100)>=45
            };
        }
    }
}
