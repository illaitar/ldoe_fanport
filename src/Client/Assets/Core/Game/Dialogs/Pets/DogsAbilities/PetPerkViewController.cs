// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.PetPerkViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PetPerks;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class PetPerkViewController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public GameObject Root;

        [Space]
        public CustomText TitleLabel;
        public CustomText RarityLabel;
        public CustomText DescriptionLabel;

        [Space]
        public Image BorderRing;
        public Image BackgrounIcon;
        public Image Icon;

        [Space]
        public AnimationCurve SelectedSizeAnimation;

        [Space]
        public AnimationCurve TimeBetweenChanges;

        [Range(0f, 1000f)]
        public float ShowChoosenPerkAnimationTime;

        [Range(0f, 1000f)]
        public int ChoosePerksCount = 20;

        [Range(0f, 100f)]
        public float StartAnimationDelay = 1f;

        [Space]
        public CanvasGroup Group;
        public Sprite EmptySprite;

        [Space]
        [SerializeField]
        private DogsPerksChanceContainer _perksChanceContainer;

        private PerkViewDescription _description;
        private Color _originBorderRingColor;
        private Color _originBackgroundIconColor;
        private Color _originRarityLabelColor;
        private Color _originIconColor;
        private GameManager _manager;
        private List<PetPerkDescription> _perksList;
        private DogPerkRarityColorSetViewDescription _colorSetViewDescription;
        private Coroutine _choosePerkCoroutine;
        private Coroutine _animateChoosenPerkCoroutine;
        private RectTransform _rectTransform;
        private bool _hintEnabled;
        private ContentView _contentView;

        // PORTED_RVA: 0x4ef8924, 0x4ef89d4
        public event Action<PetPerkViewController> OnAnimationFinished;

        // PORTED_RVA: 0x4ef8a84
        public void Init(
            GameManager manager,
            PerkViewDescription description,
            DogPerkRarityColorSetViewDescription colorSetViewDescription,
            IPetInventoryStack petStack,
            bool enableHint = true,
            PerkInRankViewDescription perkInRankViewDescription = null)
        {
            _manager = manager;
            _hintEnabled = enableHint;
            _colorSetViewDescription = colorSetViewDescription;
            _description = description;

            if (_description != null)
            {
                SetText(_description);
                SetIconColors(_manager, _description, _colorSetViewDescription);
                _rectTransform = (RectTransform)Root.transform;
            }

            if (perkInRankViewDescription != null)
            {
                UpdatePerksChance(petStack, perkInRankViewDescription);
            }

            DogRarityColorsViewDescription commonColors = _colorSetViewDescription.RarityColorSets["common"];
            _originRarityLabelColor = commonColors.Title;
            _originBorderRingColor = commonColors.Ring;
            _originIconColor = commonColors.Icon;
            _originBackgroundIconColor = commonColors.Background;

            Icon.rectTransform.localScale = Vector3.one;
            if (Group != null)
            {
                Group.alpha = 1f;
            }
            if (!Root.activeSelf)
            {
                Root.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4ef8f58
        private void SetIconColors(GameManager manager, PerkViewDescription description, DogPerkRarityColorSetViewDescription colorSetViewDescription)
        {
            DogRarityColorsViewDescription rarityColors = colorSetViewDescription.RarityColorSets[description.RarityColorSetName];
            if (BorderRing != null)
            {
                BorderRing.SetPreparedColor(rarityColors.Ring);
            }
            if (BackgrounIcon != null)
            {
                BackgrounIcon.SetPreparedColor(rarityColors.Background);
            }
            if (RarityLabel != null)
            {
                RarityLabel.color = rarityColors.Title;
            }
            if (Icon != null)
            {
                Icon.sprite = manager.LoadManager.GetSprite(description.IconName);
                Icon.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x4ef8cdc
        private void SetText(PerkViewDescription description)
        {
            if (TitleLabel != null)
            {
                TitleLabel.text = LocalizationManager.GetTermTranslation(description.Title, true);
            }
            if (RarityLabel != null)
            {
                RarityLabel.text = LocalizationManager.GetTermTranslation(description.RarityDescription, true);
            }
            if (DescriptionLabel != null)
            {
                DescriptionLabel.text = description.Description.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            }
        }

        // PORTED_RVA: 0x4ef9134
        private void UpdatePerksChance(IPetInventoryStack petStack, PerkInRankViewDescription perkInRank)
        {
            if (_perksChanceContainer == null)
            {
                return;
            }

            IAmount stateAmount = _manager.References.Amounts[perkInRank.DropChanceStateId].Amount;
            _perksChanceContainer.SetChanceState((int)stateAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));

            Arguments args = new Arguments(_manager.EntityContext.Arguments);
            args.AddString("pet_breed", petStack.PetDescription.Breed);
            double chance = Math.Round(perkInRank.PerkDropChance.Generate(_manager.Player, args) * 100.0, 2);
            _perksChanceContainer.SetChanceText(chance.ToString(System.Globalization.CultureInfo.InvariantCulture) + "%");
        }

        // PORTED_RVA: 0x4ef95c0
        public void Animate(float startDelay, ContentView contentView)
        {
            _contentView = contentView;
            _perksList = new List<PetPerkDescription>(_manager.References.PetPerks.Values);
            Group.alpha = 1f;
            Icon.SetPreparedColor(_originIconColor);
            BackgrounIcon.SetPreparedColor(_originIconColor);
            _choosePerkCoroutine = StartCoroutine(PlayPerkSelectionAnimation(startDelay, ChoosePerksCount));
        }

        // PORTED_RVA: 0x4ef9708
        public IEnumerator PlayPerkSelectionAnimation(float delayBeforeStart, int perksCount)
        {
            SetEmpty();
            yield return new WaitForSeconds(delayBeforeStart);
            if (Group != null)
            {
                Group.alpha = 1f;
            }

            int step = 0;
            double lastChangeTime = Time.time;
            string lastIconId = string.Empty;
            while (step < perksCount)
            {
                if (lastChangeTime + TimeBetweenChanges.Evaluate((float)step / perksCount) < Time.time)
                {
                    step++;
                    lastChangeTime = Time.time;
                    int lastIndex = -1;
                    while (true)
                    {
                        PetPerkDescription randomPerk = _perksList[Random.Range(0, _perksList.Count)];
                        IDictionary<string, object> perkNode = _manager.References.Dialogs["pet_perks"].Params.GetNode("perks").GetNode(randomPerk.Id);
                        string iconId = perkNode.GetString("icon", string.Empty);
                        int checkIndex = Random.Range(0, _perksList.Count);
                        if (lastIndex != checkIndex && iconId != lastIconId)
                        {
                            lastIconId = iconId;
                            IDictionary<string, object> fullPerkNode = _manager.References.Dialogs["pet_perks"].Params.GetNode("perks").GetNode(randomPerk.Id);
                            string colorSetName = fullPerkNode.GetString("color_set_name", string.Empty);
                            DogRarityColorsViewDescription colorSet = _colorSetViewDescription.RarityColorSets[colorSetName];
                            if (BackgrounIcon != null)
                            {
                                BackgrounIcon.SetPreparedColor(colorSet.Background);
                            }
                            if (Icon != null)
                            {
                                Icon.sprite = _manager.LoadManager.GetSprite(fullPerkNode.GetString("icon", string.Empty));
                            }
                            if (BorderRing != null)
                            {
                                BorderRing.SetPreparedColor(colorSet.Ring);
                            }
                            _manager.SoundManager.PlaySound(_contentView.ParamsNode.GetString("sound_change_perk", string.Empty));
                            break;
                        }
                        lastIndex = checkIndex;
                    }
                }
                yield return new WaitForEndOfFrame();
            }

            SetText(_description);
            SetIconColors(_manager, _description, _colorSetViewDescription);
            Group.blocksRaycasts = true;
            string soundKey = _description.RarityColorSetName == "common" ? "sound_common_perk_choosed" : "sound_rare_perk_choosed";
            _manager.SoundManager.PlaySound(_contentView.ParamsNode.GetString(soundKey, string.Empty));
            _animateChoosenPerkCoroutine = StartCoroutine(PlaySelectedAnimation(ShowChoosenPerkAnimationTime));
            _choosePerkCoroutine = null;
        }

        // PORTED_RVA: 0x4ef97bc
        public IEnumerator PlaySelectedAnimation(double animationTime)
        {
            double elapsed = 0.0;
            while (elapsed < animationTime)
            {
                float scale = SelectedSizeAnimation.Evaluate((float)(elapsed / animationTime));
                Icon.rectTransform.localScale = new Vector3(scale, scale, scale);
                yield return new WaitForEndOfFrame();
                elapsed += Time.deltaTime;
            }
            Icon.rectTransform.localScale = Vector3.one;
            _animateChoosenPerkCoroutine = null;
            CallOnAnimationFinished();
        }

        // PORTED_RVA: 0x4ef9860
        public void SetEmpty()
        {
            if (Group != null)
            {
                Group.alpha = 0.5f;
            }
            if (EmptySprite != null)
            {
                Icon.sprite = EmptySprite;
            }
            if (TitleLabel != null)
            {
                TitleLabel.text = string.Empty;
            }
            if (BackgrounIcon != null)
            {
                BackgrounIcon.SetPreparedColor(_originBackgroundIconColor);
            }
            if (BorderRing != null)
            {
                BorderRing.color = _originBorderRingColor;
            }
        }

        // PORTED_RVA: 0x4ef99e8
        protected virtual void CallOnAnimationFinished()
        {
            OnAnimationFinished?.Invoke(this);
        }

        // PORTED_RVA: 0x4ef9a08
        public void PrepareForAnimatedAppearance()
        {
            SetStartAnimationState();
            SetEmpty();
            Group.blocksRaycasts = false;
        }

        // PORTED_RVA: 0x4ef9a38
        private void SetStartAnimationState()
        {
            if (DescriptionLabel != null)
            {
                DescriptionLabel.text = string.Empty;
            }
            if (RarityLabel != null)
            {
                RarityLabel.text = string.Empty;
            }
            if (TitleLabel != null)
            {
                TitleLabel.text = string.Empty;
            }
            if (BackgrounIcon != null)
            {
                BackgrounIcon.SetPreparedColor(_originBackgroundIconColor);
            }
            if (RarityLabel != null)
            {
                RarityLabel.color = _originRarityLabelColor;
            }
            if (BorderRing != null)
            {
                BorderRing.color = _originBorderRingColor;
            }
        }

        // PORTED_RVA: 0x4ef9c14
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_description == null || !_hintEnabled)
            {
                return;
            }

            DogRarityColorsViewDescription rarityColors = _colorSetViewDescription.RarityColorSets[_description.RarityColorSetName];
            _manager.ModelView.TooltipModelView.ShowColoredTooltip(
                LocalizationManager.GetTermTranslation(_description.Title, true),
                _description.Description.GetLabel(_manager.Player, _manager.EntityContext.Arguments),
                rarityColors.Title);
        }

        // PORTED_RVA: 0x4ef9e20
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_description == null || !_hintEnabled)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ef9e64
        public override void Dispose()
        {
            _description = null;
            _hintEnabled = false;
            if (_choosePerkCoroutine != null)
            {
                StopCoroutine(_choosePerkCoroutine);
                _choosePerkCoroutine = null;
            }
            if (_animateChoosenPerkCoroutine != null)
            {
                StopCoroutine(_animateChoosenPerkCoroutine);
                _animateChoosenPerkCoroutine = null;
            }
            if (Root.activeSelf)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ef9ee8
        public PetPerkViewController()
        {
        }
    }
}
