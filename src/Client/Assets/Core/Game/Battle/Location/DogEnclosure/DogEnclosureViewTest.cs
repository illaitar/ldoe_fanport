// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewTest
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewTest : MonoBehaviour
    {
        [SerializeField]
        private DogsEnclosureViewContainer _container;
        private DogsEnclosureViewController _controller;

        // PORTED_RVA: 0x4b7291c
        public void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Space))
            {
                return;
            }

            List<DogEnclosureViewRecord> dogs = new List<DogEnclosureViewRecord>();
            List<InventoryStackDescription> petStacks = References.Instance.InventoryStacks.Values.Where(stack => stack.Type == "pet").ToList();
            for (int i = 0; i < 2; i++)
            {
                dogs.Add(new DogEnclosureViewRecord(GetStack(petStacks)));
            }

            List<DogEnclosureViewRecord> puppies = new List<DogEnclosureViewRecord>();
            List<InventoryStackDescription> childStacks = References.Instance.InventoryStacks.Values.Where(stack => stack.Type == "child_pet").ToList();
            for (int i = 0; i < 3; i++)
            {
                puppies.Add(new DogEnclosureViewRecord(GetStack(childStacks)));
            }

            _controller = new DogsEnclosureViewController(GameManager.Instance, _container);
            _controller.Activate();
            _controller.DrawDogs(dogs.ToArray(), puppies.ToArray());
        }

        // PORTED_RVA: 0x4b72e7c
        private PetInventoryStack GetStack(List<InventoryStackDescription> stacks)
        {
            PetInventoryStackDescription description = (PetInventoryStackDescription)stacks[Random.Range(0, stacks.Count)];
            PetInventoryStack stack = new PetInventoryStack(description.Id, description, EmptyRaw<object>.Default);
            stack.SetGender(Random.Range(0, 2));
            stack.SetName("Dog");
            List<string> colors = References.Instance.PetColorsView
                .Where(colorSet => colorSet.Value.Breed == stack.PetDescription.Breed)
                .Select(colorSet => colorSet.Key)
                .ToList();
            stack.SetColor(colors[Random.Range(0, colors.Count)]);
            return stack;
        }

        // PORTED_RVA: 0x4b733ec
        public DogEnclosureViewTest()
        {
        }
    }
}
