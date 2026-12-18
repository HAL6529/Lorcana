using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_183_JA_05 : CardInfo
{
    public CardInfo_183_JA_05()
    {
        this.cardNo = "183_JA_05";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "白雪姫";
        this.cardName2 = "博愛なる姫君";
        this.power = 3;
        this.toughness = 5;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.AubreyArcher;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Princess, EnumController.Class.Knight };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【白騎士姫】このキャラクターはあなたの場の他の騎士・キャラクターと同じ数の耐久+１を得る。（このキャラクターに与えられるダメージは他の騎士と同じ数だけ減る。）";
    }
}
