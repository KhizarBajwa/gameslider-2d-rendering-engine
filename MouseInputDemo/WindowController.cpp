#include "MainGame.h"
#include <SDL3/SDL.h>
#include <iostream>

int MainGame::run() {
    if (!SDL_Init(SDL_INIT_VIDEO)) {
        std::cerr << "SDL initialization failed: " << SDL_GetError() << '\n';
        return 1;
    }

    SDL_Window* window = SDL_CreateWindow("Game Engine", 720, 720, 0);
    if (!window) {
        std::cerr << "Window creation failed: " << SDL_GetError() << '\n';
        SDL_Quit();
        return 1;
    }

    SDL_Event event;
    int result = 0;
    while (true) {
        if (!SDL_WaitEvent(&event)) {
            std::cerr << "Event error: " << SDL_GetError() << '\n';
            result = 1;
            break;
        }
        if (event.type == SDL_EVENT_QUIT || event.type == SDL_EVENT_WINDOW_CLOSE_REQUESTED)
            break;
        if (event.type == SDL_EVENT_MOUSE_MOTION)
            std::cout << event.motion.x << "  " << event.motion.y << '\n';
    }

    SDL_DestroyWindow(window);
    SDL_Quit();
    return result;
}
