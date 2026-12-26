// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseCodeCorpseLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Text;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseCodeCorpseLocationAction : UseCharacterLocationAction
    {
        public string Code
        {
            // PORTED_RVA: 0x45c0c38
            get;
            // PORTED_RVA: 0x45c0c40
            private set;
        }

        // PORTED_RVA: 0x45c0c48
        public UseCodeCorpseLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c0c4c
        protected override void OnInit()
        {
            using (Dictionary<string, CodeLocation>.Enumerator enumerator = _context.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    CodeLocation codeLocation = enumerator.Current.Value;
                    if (codeLocation != null)
                    {
                        Code = ReadCode(codeLocation);
                    }
                }
            }
        }

        // PORTED_RVA: 0x45c0dc0
        private string ReadCode(CodeLocation codeLocation)
        {
            List<int> digits = codeLocation.GetActualCode();
            StringBuilder sb = new StringBuilder();
            foreach (int digit in digits)
            {
                sb.Append(digit);
            }
            return sb.ToString();
        }
    }
}
