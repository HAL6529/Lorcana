using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_213_JA_04 : CardInfo
{
    public CardInfo_213_JA_04()
    {
        this.cardNo = "213_JA_04";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "We Don’t Talk About Bruno";
        this.cardName2 = "秘密のブルーノ";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.VictorYanoCovarrubias;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻し、その後そのプレイヤーはカードを１枚ランダムに選んで捨てる。";
    }
}
