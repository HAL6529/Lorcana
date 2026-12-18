using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_109_JA_08 : CardInfo
{
    public CardInfo_109_JA_08()
    {
        this.cardNo = "109_JA_08";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "フック船長";
        this.cardName2 = "海賊王";
        this.power = 4;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.KennethAnderson;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Villain, EnumController.Class.King, EnumController.Class.Pirate, EnumController.Class.Captain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3 };
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "変身３（３(インク)を支払うことであなたの《フック船長》の上にこのカードをプレイしてもよい。）\r\n 【全力で叩き潰せ！】あなたの各ターンに一度、対戦相手のキャラクター１体がダメージを受けるたび、あなたの海賊・キャラクター全員はこのターン、+２(攻撃力)され、耐久 +２を得る。（耐久 +２を持つキャラクターに与えられるダメージは２減る。）";
    }
}
