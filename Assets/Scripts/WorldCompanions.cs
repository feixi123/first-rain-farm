namespace FirstRain
{
    public partial class WorldGame
    {
        public void GivePetGift(int petId, int cropId)
        {
            if (State == null || petId < 0 || petId >= State.pets.Length || cropId < 0 || cropId >= 8 || !State.pets[petId].owned)
            {
                Say("请先邀请宠物入住。");
                return;
            }
            if (State.produce[cropId] <= 0)
            {
                Say("仓库里没有可赠送的" + WorldCatalog.CropNames[cropId] + "。");
                return;
            }
            int aromaticIndex = cropId * 5 + 2;
            bool aromatic = State.traitCounts != null && State.traitCounts.Length > aromaticIndex && State.traitCounts[aromaticIndex] > 0;
            if (aromatic) State.traitCounts[aromaticIndex]--;
            State.Consume(cropId, 1);
            int gain = aromatic || cropId == 5 ? 2 : 1;
            State.pets[petId].bond += gain;
            Say(WorldCatalog.PetNames[petId] + "收到" + WorldCatalog.CropNames[cropId] + "，亲密度 +" + gain + "。");
            Save();
        }

        public void GivePetJam(int petId)
        {
            if (State == null || State.supplies == null || State.supplies.Length <= 2 || petId < 0 || petId >= State.pets.Length || !State.pets[petId].owned)
            {
                Say("请先邀请宠物入住。");
                return;
            }
            bool boosted = State.boostedSupplies != null && State.boostedSupplies.Length > 2 && State.boostedSupplies[2] > 0;
            if (!boosted && State.supplies[2] <= 0)
            {
                Say("制作台里没有晨莓果酱。");
                return;
            }
            if (boosted) State.boostedSupplies[2]--; else State.supplies[2]--;
            int gain = boosted ? 4 : 3;
            State.pets[petId].bond += gain;
            Say(WorldCatalog.PetNames[petId] + "喜欢" + (boosted ? "精选" : "") + "晨莓果酱，亲密度 +" + gain + "。");
            Save();
        }
    }
}
