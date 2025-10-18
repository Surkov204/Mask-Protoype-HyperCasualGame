using UnityEngine;
namespace FourtySevenSunshine.MaskProtoType.Grid
{
    public class MaskTile : MonoBehaviour
    {
        private int x, y;
        private Color originSprite;
        [SerializeField] private SpriteRenderer spriteRender;

        public int X => x;
        public int Y => y;
        public SpriteRenderer SpriteRender => spriteRender;

        public void Init(int xPos, int yPos, Sprite sprite)
        {
            x = xPos;
            y = yPos;
            spriteRender.sprite = sprite;
            if(originSprite == default)
            originSprite = spriteRender.color;
        }

        public void SetHighlight(bool active)
        {
            spriteRender.color = active ? Color.gray : originSprite;
        }
    }

}
