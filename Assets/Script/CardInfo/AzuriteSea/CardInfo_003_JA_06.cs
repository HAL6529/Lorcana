using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_003_JA_06 : CardInfo
{
    public CardInfo_003_JA_06()
    {
        this.cardNo = "003_JA_06";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "くまのプーさん";
        this.cardName2 = "はちみつの海賊";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.Koni;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Pirate };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.WinnieThePooh;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）\r\n 【ぼくたち海賊なんだ】このキャラクターがクエストするたび、このターン、あなたが次に海賊・キャラクターをプレイするコストの支払いは１(インク)減る。";
    }
}
