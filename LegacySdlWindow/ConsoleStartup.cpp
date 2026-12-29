#define SDL_MAIN_HANDLED
#include <SDL.h>

// SDL 2.0.3's prebuilt SDL2main uses the pre-2015 Microsoft CRT.
extern "C" int SDL_main(int argc, char** argv);
int main(int argc, char** argv)
{
    SDL_SetMainReady();
    return SDL_main(argc, argv);
}
