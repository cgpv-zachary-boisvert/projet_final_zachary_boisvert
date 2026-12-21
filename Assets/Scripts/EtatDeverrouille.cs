using UnityEngine;

namespace EtatsCadenas
{
    public class EtatDeverrouille : EtatCadenas
    {
        public override void OnEntrer(Cadenas cadenas)
        {
            cadenas.cadenasReussi.Invoke();
            Object.Destroy(cadenas.gameObject);
        }

        public override EtatCadenas OnExecuter(Cadenas cadenas)
        {
            return this;
        }
    }
}