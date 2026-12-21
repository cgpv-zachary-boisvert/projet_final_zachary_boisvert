/** Machine a état fait avec les notes de cours **/

namespace EtatsCadenas
{
    public class EtatVerrouille : EtatCadenas
    {
        /// <summary>
        /// Passe à la saisie du code quand le joueur interagit.
        /// </summary>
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