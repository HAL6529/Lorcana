using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_113_JA_09 : CardInfo
{
    public CardInfo_113_JA_09()
    {
        this.cardNo = "113_JA_09";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ロクサーヌ";
        this.cardName2 = "パワーラインの大ファン";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.CarlosRuiz;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.Fabled_vol2;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【私をコンサートに連れてって】あなたの場に歌声を持つキャラクターがいる間、このキャラクターは+１(攻撃力)と+１(ロア値)される。";
    }
}
