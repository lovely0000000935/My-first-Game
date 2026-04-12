import os
from PIL import Image, ImageDraw

def create_gif(filename, color, width, height, frames_count=2, move_x=0):
    frames = []
    for i in range(frames_count):
        img = Image.new('RGBA', (width, height), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)
        # Draw a simple stickman or box
        offset = i * move_x
        draw.rectangle([10, 10 + offset, width - 10, height - 10], fill=color, outline="white")
        
        # add some eye to see direction
        draw.rectangle([width - 20, 20 + offset, width - 15, 25 + offset], fill="white")
        frames.append(img)
    
    frames[0].save(filename, save_all=True, append_images=frames[1:], duration=200, loop=0)

def create_image(filename, color, width, height, is_jpg=False, text=""):
    mode = 'RGB' if is_jpg else 'RGBA'
    img = Image.new(mode, (width, height), color)
    if text:
        draw = ImageDraw.Draw(img)
        draw.text((10, 10), text, fill="white")
    img.save(filename)

base_path = "c:/Users/Axelle/Desktop/angelica/"

# Backgrounds
create_image(os.path.join(base_path, "background/bg1.jpg"), "darkblue", 800, 600, True)
create_image(os.path.join(base_path, "background/bg2.jpg"), "darkgreen", 800, 600, True)

# Sprites
create_gif(os.path.join(base_path, "standing.gif"), "blue", 50, 100, 2, 2)
create_gif(os.path.join(base_path, "backwards.gif"), "blue", 50, 100, 4, -2)
create_gif(os.path.join(base_path, "forwards.gif"), "blue", 50, 100, 4, 0)
create_gif(os.path.join(base_path, "punch1.gif"), "red", 60, 100, 3, 0)
create_gif(os.path.join(base_path, "punch2.gif"), "orange", 70, 100, 3, 0)
create_gif(os.path.join(base_path, "fireball.gif"), "yellow", 30, 30, 4, 0)
create_gif(os.path.join(base_path, "FireBallFinal.gif"), "orange", 40, 40, 4, 0)

# Objects
create_image(os.path.join(base_path, "drum.png"), "brown", 50, 60)
create_image(os.path.join(base_path, "hitdrum.png"), "red", 50, 60)

print("Assets generated successfully!")
