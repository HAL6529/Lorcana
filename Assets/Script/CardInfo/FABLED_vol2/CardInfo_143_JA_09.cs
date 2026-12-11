using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_143_JA_09 : CardInfo
{
    public CardInfo_143_JA_09()
    {
        this.cardNo = "143_JA_09";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "クルエラ";
        this.cardName2 = "カリスマ・ファッショニスタ";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.Fabled_vol2;
        this.title = EnumController.Title.OneHundredAndOneDalmatians;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【季節ハズれだわ】あなたの各ターンに一度、コスト２以下のキャラクター１体が退場するたび、あなたは自分のデッキの一番上のカードをインクウェルにエグザートかつ裏向きで置く。\r\n 【辛口チェック】あなたのターンの間、対戦相手のコスト２以下のキャラクターは -１(攻撃力)される。";
    }
}
