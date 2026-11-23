@echo off
chcp 65001 >nul
set GODOT=E:\ai\杀戮尖塔2mod\.tools\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64.exe
set PROJ=E:\ai\杀戮尖塔2mod\game_decomp
start "" "%GODOT%" --path "%PROJ%" --editor
