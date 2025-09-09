import 'dart:convert';
import 'package:flutter/services.dart';
import 'package:flutter_unity_widget/flutter_unity_widget.dart';
import '../models/car.dart';

class UnityService {
  static UnityWidgetController? _unityController;
  static const String _gameObjectName = "GameManager";
  
  // Message channels
  static const String _carSelectionChannel = "car_selection";
  static const String _gameStateChannel = "game_state";
  static const String _settingsChannel = "settings";
  static const String _progressChannel = "progress";

  static void setController(UnityWidgetController controller) {
    _unityController = controller;
  }

  // Car Selection Methods
  static Future<void> sendSelectedCar(Car car) async {
    if (_unityController == null) return;
    
    final carData = {
      'id': car.id,
      'name': car.name,
      'modelPath': car.modelPath,
      'stats': {
        'speed': car.stats.speed,
        'acceleration': car.stats.acceleration,
        'handling': car.stats.handling,
        'braking': car.stats.braking,
      }
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnCarSelected',
      jsonEncode(carData),
    );
  }

  static Future<void> sendCarCustomization(Map<String, dynamic> customization) async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnCarCustomization',
      jsonEncode(customization),
    );
  }

  // Game State Methods
  static Future<void> startGame() async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'StartGame',
      '',
    );
  }

  static Future<void> pauseGame() async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'PauseGame',
      '',
    );
  }

  static Future<void> resumeGame() async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'ResumeGame',
      '',
    );
  }

  static Future<void> exitGame() async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'ExitGame',
      '',
    );
  }

  // Settings Methods
  static Future<void> sendGraphicsSettings(String quality) async {
    if (_unityController == null) return;
    
    final settings = {
      'quality': quality,
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnGraphicsSettings',
      jsonEncode(settings),
    );
  }

  static Future<void> sendAudioSettings(double soundVolume, double musicVolume) async {
    if (_unityController == null) return;
    
    final settings = {
      'soundVolume': soundVolume,
      'musicVolume': musicVolume,
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnAudioSettings',
      jsonEncode(settings),
    );
  }

  static Future<void> sendControlSettings(Map<String, dynamic> controls) async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnControlSettings',
      jsonEncode(controls),
    );
  }

  // Weather and Environment
  static Future<void> setWeather(String weatherType) async {
    if (_unityController == null) return;
    
    final weatherData = {
      'type': weatherType,
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnWeatherChange',
      jsonEncode(weatherData),
    );
  }

  static Future<void> setTimeOfDay(double time) async {
    if (_unityController == null) return;
    
    final timeData = {
      'time': time,
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnTimeChange',
      jsonEncode(timeData),
    );
  }

  // Mission and Progress
  static Future<void> startMission(String missionId) async {
    if (_unityController == null) return;
    
    final missionData = {
      'missionId': missionId,
    };
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnMissionStart',
      jsonEncode(missionData),
    );
  }

  // Message Handlers (called from Unity)
  static void handleUnityMessage(String message) {
    try {
      final data = jsonDecode(message);
      final type = data['type'] as String;
      
      switch (type) {
        case 'game_started':
          _handleGameStarted(data);
          break;
        case 'game_paused':
          _handleGamePaused(data);
          break;
        case 'game_ended':
          _handleGameEnded(data);
          break;
        case 'score_updated':
          _handleScoreUpdated(data);
          break;
        case 'mission_completed':
          _handleMissionCompleted(data);
          break;
        case 'car_damaged':
          _handleCarDamaged(data);
          break;
        case 'achievement_unlocked':
          _handleAchievementUnlocked(data);
          break;
        case 'error':
          _handleError(data);
          break;
        default:
          print('Unknown Unity message type: $type');
      }
    } catch (e) {
      print('Error parsing Unity message: $e');
    }
  }

  static void _handleGameStarted(Map<String, dynamic> data) {
    print('Game started in Unity');
    // Notify Flutter UI that game has started
    _notifyFlutter('game_started', data);
  }

  static void _handleGamePaused(Map<String, dynamic> data) {
    print('Game paused in Unity');
    _notifyFlutter('game_paused', data);
  }

  static void _handleGameEnded(Map<String, dynamic> data) {
    print('Game ended in Unity');
    final score = data['score'] ?? 0;
    final time = data['time'] ?? 0;
    _notifyFlutter('game_ended', {'score': score, 'time': time});
  }

  static void _handleScoreUpdated(Map<String, dynamic> data) {
    final score = data['score'] ?? 0;
    _notifyFlutter('score_updated', {'score': score});
  }

  static void _handleMissionCompleted(Map<String, dynamic> data) {
    final missionId = data['missionId'] ?? '';
    final reward = data['reward'] ?? 0;
    _notifyFlutter('mission_completed', {
      'missionId': missionId,
      'reward': reward,
    });
  }

  static void _handleCarDamaged(Map<String, dynamic> data) {
    final damage = data['damage'] ?? 0.0;
    final health = data['health'] ?? 100.0;
    _notifyFlutter('car_damaged', {
      'damage': damage,
      'health': health,
    });
  }

  static void _handleAchievementUnlocked(Map<String, dynamic> data) {
    final achievementId = data['achievementId'] ?? '';
    _notifyFlutter('achievement_unlocked', {
      'achievementId': achievementId,
    });
  }

  static void _handleError(Map<String, dynamic> data) {
    final error = data['error'] ?? 'Unknown error';
    print('Unity error: $error');
    _notifyFlutter('error', {'error': error});
  }

  // Event stream for Flutter to listen to Unity messages
  static final _eventController = StreamController<Map<String, dynamic>>.broadcast();
  static Stream<Map<String, dynamic>> get eventStream => _eventController.stream;

  static void _notifyFlutter(String type, Map<String, dynamic> data) {
    _eventController.add({
      'type': type,
      'data': data,
    });
  }

  // Utility Methods
  static Future<bool> isUnityLoaded() async {
    return _unityController != null;
  }

  static Future<void> unloadUnity() async {
    if (_unityController != null) {
      await _unityController!.unload();
      _unityController = null;
    }
  }

  static void dispose() {
    _eventController.close();
  }

  // Debug Methods
  static Future<void> sendDebugMessage(String message) async {
    if (_unityController == null) return;
    
    await _unityController!.postMessage(
      _gameObjectName,
      'OnDebugMessage',
      message,
    );
  }

  static Future<Map<String, dynamic>?> getGameState() async {
    if (_unityController == null) return null;
    
    // This would require Unity to send back the current state
    await _unityController!.postMessage(
      _gameObjectName,
      'GetGameState',
      '',
    );
    
    // In a real implementation, you'd wait for a response
    return null;
  }
}

