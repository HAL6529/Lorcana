using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_200_JA_06 : CardInfo
{
    public CardInfo_200_JA_06()
    {
        this.cardNo = "200_JA_06";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "キング・センサーコア";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【王家の象徴】あなたのプリンス/王様・キャラクターは耐久+１を得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）\r\n 【王族の捜索】(エグザード)，２(インク)：あなたのデッキの一番上のカードを公開する。それがプリンス / 王様・キャラクター・カードなら、手札に加えてもよい。公開したカードが手札に加えられていないなら、デッキの一番上に置く。";
    }
}
