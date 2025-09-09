import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';

class SettingsProvider extends ChangeNotifier {
  bool _isDarkMode = false;
  double _soundVolume = 1.0;
  double _musicVolume = 0.8;
  String _languageCode = 'ar';
  String _graphicsQuality = 'high';
  bool _vibrationEnabled = true;

  bool get isDarkMode => _isDarkMode;
  double get soundVolume => _soundVolume;
  double get musicVolume => _musicVolume;
  String get languageCode => _languageCode;
  String get graphicsQuality => _graphicsQuality;
  bool get vibrationEnabled => _vibrationEnabled;

  Locale get locale => Locale(_languageCode);

  SettingsProvider() {
    _loadSettings();
  }

  Future<void> _loadSettings() async {
    final prefs = await SharedPreferences.getInstance();
    _isDarkMode = prefs.getBool('dark_mode') ?? false;
    _soundVolume = prefs.getDouble('sound_volume') ?? 1.0;
    _musicVolume = prefs.getDouble('music_volume') ?? 0.8;
    _languageCode = prefs.getString('language_code') ?? 'ar';
    _graphicsQuality = prefs.getString('graphics_quality') ?? 'high';
    _vibrationEnabled = prefs.getBool('vibration_enabled') ?? true;
    notifyListeners();
  }

  Future<void> setDarkMode(bool value) async {
    _isDarkMode = value;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setBool('dark_mode', value);
  }

  Future<void> setSoundVolume(double value) async {
    _soundVolume = value;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setDouble('sound_volume', value);
  }

  Future<void> setMusicVolume(double value) async {
    _musicVolume = value;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setDouble('music_volume', value);
  }

  Future<void> setLanguage(String languageCode) async {
    _languageCode = languageCode;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString('language_code', languageCode);
  }

  Future<void> setGraphicsQuality(String quality) async {
    _graphicsQuality = quality;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString('graphics_quality', quality);
  }

  Future<void> setVibrationEnabled(bool value) async {
    _vibrationEnabled = value;
    notifyListeners();
    
    final prefs = await SharedPreferences.getInstance();
    await prefs.setBool('vibration_enabled', value);
  }

  Future<void> resetSettings() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.clear();
    
    _isDarkMode = false;
    _soundVolume = 1.0;
    _musicVolume = 0.8;
    _languageCode = 'ar';
    _graphicsQuality = 'high';
    _vibrationEnabled = true;
    
    notifyListeners();
  }
}

