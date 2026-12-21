namespace EtatsCadenas
{
    public class EtatVerrouille : EtatCadenas
    {
        public override EtatCadenas OnExecuter(Cadenas cadenas)
        {
            if (cadenas.InteractionDemandee)
            {
                return new EtatSaisieCode();
            }

            return this;
        }
    }
}