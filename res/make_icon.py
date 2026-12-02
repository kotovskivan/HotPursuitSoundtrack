# Иконка Hot Pursuit Soundtrack — «HP-сигнал» (02.12.2026). Мастера лежат рядом: icon-1024.png, icon-256.png, icon-16/32/48.png.
# 16 / 32 / 48 / 256 берутся готовыми, остальные размеры — уменьшение мастера 1024 с легкой резкостью.
# Выход: res/app.ico (16..256), web/img/app.ico, web/img/icon-{16,32,48,192,256}.png (значок окна), web/img/modicon.png.
# Запуск: python -P res/make_icon.py  (нужен Pillow)
import io, os, struct
from PIL import Image, ImageFilter

RES = os.path.dirname(os.path.abspath(__file__))
IMG = os.path.join(RES, "..", "web", "img")


def render(size):
    ready = os.path.join(RES, f"icon-{size}.png")
    if os.path.exists(ready):
        return Image.open(ready).convert("RGBA")
    big = Image.open(os.path.join(RES, "icon-1024.png")).convert("RGBA")
    im = big.convert("RGBa").resize((size, size), Image.LANCZOS).convert("RGBA")
    if size <= 128:
        rgb = im.convert("RGB").filter(ImageFilter.UnsharpMask(radius=0.6, percent=70, threshold=0))
        rgb.putalpha(im.getchannel("A"))
        im = rgb
    return im


def dib(im):
    """картинка в ICO как BMP 32 бита (мелкие размеры Windows читает надежнее, чем PNG)"""
    w, h = im.size
    head = struct.pack("<IiiHHIIiiII", 40, w, h * 2, 1, 32, 0, 0, 0, 0, 0, 0)
    pix = im.transpose(Image.FLIP_TOP_BOTTOM).tobytes("raw", "BGRA")
    row = ((w + 31) // 32) * 4
    mask = bytearray(row * h)
    a = im.getchannel("A").transpose(Image.FLIP_TOP_BOTTOM).load()
    for y in range(h):
        for x in range(w):
            if a[x, y] == 0:
                mask[y * row + x // 8] |= 0x80 >> (x % 8)
    return head + pix + bytes(mask)


def png(im):
    b = io.BytesIO()
    im.save(b, "PNG", optimize=True)
    return b.getvalue()


def write_ico(path, sizes):
    blobs = [(s, png(render(s)) if s >= 256 else dib(render(s))) for s in sizes]
    off = 6 + 16 * len(blobs)
    out = struct.pack("<HHH", 0, 1, len(blobs))
    for s, b in blobs:
        out += struct.pack("<BBBBHHII", s % 256, s % 256, 0, 0, 1, 32, len(b), off)
        off += len(b)
    with open(path, "wb") as f:
        f.write(out + b"".join(b for _, b in blobs))


SIZES = [16, 20, 24, 32, 40, 48, 64, 256]
write_ico(os.path.join(RES, "app.ico"), SIZES)
write_ico(os.path.join(IMG, "app.ico"), SIZES)
for s in (16, 32, 48, 192, 256):
    render(s).save(os.path.join(IMG, f"icon-{s}.png"), optimize=True)
render(128).save(os.path.join(IMG, "modicon.png"), optimize=True)
print("ok")
