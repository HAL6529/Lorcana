using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_08 : CardInfo
{
    public CardInfo_165_JA_08()
    {
        this.cardNo = "165_JA_08";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ナニ";
        this.cardName2 = "強だつ作戦の首ぼう者";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlexAccorsi;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【計画通りにやって】(エグザード)：他のキャラクター１体を選び、そのキャラクターはこのターン、耐久+２を得る。（耐久+２を持つキャラクターに与えられるダメージは２減る。）\r\n 【あんたにかかってるのよ、リロ】あなたの《リロ》という名前のキャラクターは支援を得る。（支援を持つキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、それの(攻撃力)を選んだキャラクターの(攻撃力)に加えてもよい。）";
    }
}
