namespace EtatsCadenas
{
    public abstract class EtatCadenas
    {
        public virtual void OnEntrer(Cadenas cadenas)
        {
        }

        public abstract EtatCadenas OnExecuter(Cadenas cadenas);

        public virtual void OnSortir(Cadenas cadenas)
        {
        }
    }
}