/** Machine a état fait avec les notes de cours **/

using UnityEngine;

namespace EtatsCadenas
{
    public class EtatDeverrouille : EtatCadenas
    {
        /// <summary>
        /// Déclenche l'événement de réussite, puis détruit le cadenas.
        /// </summary>
        public override void OnEntrer(Cadenas cadenas)
        {
            cadenas.cadenasReussi.Invoke();
            Object.Destroy(cadenas.gameObject);
        }

        /// <summary>
        /// Reste dans cet état, car il n'y a plus de transition.
        /// </summary>
        public override EtatCadenas OnExecuter(Cadenas cadenas)
        {
            return this;
        }
    }
}