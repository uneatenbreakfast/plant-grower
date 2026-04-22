from PIL import Image
import os

screenshots_dir = r"C:\Repos\plant-grower\screenshots"
files = [
    "game_capture_20260408_113248.png",  # Before tests (265KB)
    "game_capture_20260408_113318.png",  # During tests (2.9MB)
    "game_capture_20260408_113510.png",  # After tests (2.9MB)
    "game_capture_20260408_115526.png",  # Latest (2.9MB)
]

print("=" * 60)
print("SCREENSHOT ANALYSIS")
print("=" * 60)

for filename in files:
    filepath = os.path.join(screenshots_dir, filename)
    if os.path.exists(filepath):
        img = Image.open(filepath)
        file_size = os.path.getsize(filepath)
        
        print(f"\n{filename}")
        print(f"  File size: {file_size:,} bytes ({file_size/1024/1024:.2f} MB)")
        print(f"  Dimensions: {img.size[0]}x{img.size[1]}")
        print(f"  Mode: {img.mode}")
        
        # Get dominant colors
        colors = img.getcolors(maxcolors=100000)
        if colors:
            colors_sorted = sorted(colors, key=lambda x: x[0], reverse=True)[:10]
            print(f"  Top colors (count, RGB):")
            for count, color in colors_sorted[:5]:
                if isinstance(color, int):
                    print(f"    {count:,}: grayscale({color})")
                else:
                    print(f"    {count:,}: RGB{color}")
        
        # Check for specific game colors
        # Sky blue: RGB(135, 207, 235) - Color(0.53, 0.81, 0.92)
        # Ground green: RGB(33, 140, 33) - Color(0.13, 0.55, 0.13)
        # Underground brown: RGB(61, 38, 23) - Color(0.24, 0.15, 0.09)
        # Seed brown: RGB(140, 69, 18) - Color(0.55, 0.27, 0.07)
        # Water blue: RGB(31, 143, 255) - Color(0.12, 0.56, 1.0)
        # Mineral purple: RGB(153, 51, 204) - Color(0.6, 0.2, 0.8)
        
        # Sample specific regions
        width, height = img.size
        
        # Check HUD area (top portion)
        hud_region = img.crop((0, 0, width, min(100, height)))
        hud_colors = hud_region.getcolors(maxcolors=50000)
        if hud_colors:
            hud_sorted = sorted(hud_colors, key=lambda x: x[0], reverse=True)[:3]
            print(f"  HUD region colors (top 100px):")
            for count, color in hud_sorted:
                if not isinstance(color, int):
                    print(f"    {count:,}: RGB{color}")
        
        # Count unique colors
        all_pixels = list(img.getdata())
        unique_colors = len(set(all_pixels))
        print(f"  Unique colors: {unique_colors:,}")
        
        # Check if image appears duplicated/glitched
        # If same pixels repeat in patterns, it might indicate a rendering bug
        if file_size > 1000000:  # > 1MB
            print(f"  ⚠️  Large file size suggests many unique pixels or high complexity")
    else:
        print(f"\n{filename} - NOT FOUND")

print("\n" + "=" * 60)
