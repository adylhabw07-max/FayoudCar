import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_unity_widget/flutter_unity_widget.dart';
import 'package:provider/provider.dart';
import '../providers/game_provider.dart';
import '../providers/settings_provider.dart';
import '../services/unity_service.dart';
import '../widgets/game_ui_overlay.dart';
import '../widgets/pause_menu.dart';
import '../widgets/loading_overlay.dart';

class GameScreen extends StatefulWidget {
  const GameScreen({super.key});

  @override
  State<GameScreen> createState() => _GameScreenState();
}

class _GameScreenState extends State<GameScreen> with WidgetsBindingObserver {
  UnityWidgetController? _unityController;
  bool _isUnityLoaded = false;
  bool _isGamePaused = false;
  bool _isLoading = true;
  String _loadingMessage = 'جاري تحميل اللعبة...';
  
  // Game state
  double _currentScore = 0;
  double _gameTime = 0;
  double _carHealth = 100;
  String _currentMission = '';

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addObserver(this);
    _initializeGame();
    _listenToUnityEvents();
  }

  @override
  void dispose() {
    WidgetsBinding.instance.removeObserver(this);
    _unityController?.dispose();
    super.dispose();
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState state) {
    switch (state) {
      case AppLifecycleState.paused:
        if (_isUnityLoaded && !_isGamePaused) {
          _pauseGame();
        }
        break;
      case AppLifecycleState.resumed:
        // Game will be resumed manually by user
        break;
      default:
        break;
    }
  }

  void _initializeGame() async {
    final gameProvider = Provider.of<GameProvider>(context, listen: false);
    final settingsProvider = Provider.of<SettingsProvider>(context, listen: false);
    
    // Wait a bit for Unity to initialize
    await Future.delayed(const Duration(seconds: 2));
    
    if (mounted) {
      setState(() {
        _loadingMessage = 'جاري إعداد السيارة...';
      });
    }
    
    // Send selected car to Unity
    if (gameProvider.selectedCar != null) {
      await UnityService.sendSelectedCar(gameProvider.selectedCar!);
    }
    
    // Send settings to Unity
    await UnityService.sendGraphicsSettings(settingsProvider.graphicsQuality);
    await UnityService.sendAudioSettings(
      settingsProvider.soundVolume,
      settingsProvider.musicVolume,
    );
    
    if (mounted) {
      setState(() {
        _loadingMessage = 'جاري بدء اللعبة...';
      });
    }
    
    await Future.delayed(const Duration(seconds: 1));
    
    // Start the game
    await UnityService.startGame();
    
    if (mounted) {
      setState(() {
        _isLoading = false;
      });
    }
  }

  void _listenToUnityEvents() {
    UnityService.eventStream.listen((event) {
      final type = event['type'] as String;
      final data = event['data'] as Map<String, dynamic>;
      
      switch (type) {
        case 'game_started':
          _handleGameStarted();
          break;
        case 'game_paused':
          _handleGamePaused();
          break;
        case 'game_ended':
          _handleGameEnded(data);
          break;
        case 'score_updated':
          _handleScoreUpdated(data);
          break;
        case 'car_damaged':
          _handleCarDamaged(data);
          break;
        case 'mission_completed':
          _handleMissionCompleted(data);
          break;
        case 'achievement_unlocked':
          _handleAchievementUnlocked(data);
          break;
        case 'error':
          _handleError(data);
          break;
      }
    });
  }

  void _handleGameStarted() {
    if (mounted) {
      setState(() {
        _isLoading = false;
      });
    }
  }

  void _handleGamePaused() {
    if (mounted) {
      setState(() {
        _isGamePaused = true;
      });
    }
  }

  void _handleGameEnded(Map<String, dynamic> data) {
    final score = data['score']?.toDouble() ?? 0.0;
    final time = data['time']?.toDouble() ?? 0.0;
    
    _showGameEndDialog(score, time);
  }

  void _handleScoreUpdated(Map<String, dynamic> data) {
    final score = data['score']?.toDouble() ?? 0.0;
    if (mounted) {
      setState(() {
        _currentScore = score;
      });
    }
  }

  void _handleCarDamaged(Map<String, dynamic> data) {
    final health = data['health']?.toDouble() ?? 100.0;
    if (mounted) {
      setState(() {
        _carHealth = health;
      });
    }
  }

  void _handleMissionCompleted(Map<String, dynamic> data) {
    final missionId = data['missionId'] as String? ?? '';
    final reward = data['reward']?.toInt() ?? 0;
    
    _showMissionCompletedDialog(missionId, reward);
  }

  void _handleAchievementUnlocked(Map<String, dynamic> data) {
    final achievementId = data['achievementId'] as String? ?? '';
    _showAchievementDialog(achievementId);
  }

  void _handleError(Map<String, dynamic> data) {
    final error = data['error'] as String? ?? 'خطأ غير معروف';
    _showErrorDialog(error);
  }

  void _pauseGame() async {
    await UnityService.pauseGame();
    if (mounted) {
      setState(() {
        _isGamePaused = true;
      });
    }
  }

  void _resumeGame() async {
    await UnityService.resumeGame();
    if (mounted) {
      setState(() {
        _isGamePaused = false;
      });
    }
  }

  void _exitGame() async {
    await UnityService.exitGame();
    if (mounted) {
      Navigator.of(context).pop();
    }
  }

  void _showGameEndDialog(double score, double time) {
    showDialog(
      context: context,
      barrierDismissible: false,
      builder: (context) => AlertDialog(
        title: const Text('انتهت اللعبة'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('النقاط: ${score.toInt()}'),
            Text('الوقت: ${_formatTime(time)}'),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () {
              Navigator.of(context).pop();
              _exitGame();
            },
            child: const Text('العودة للقائمة'),
          ),
          ElevatedButton(
            onPressed: () {
              Navigator.of(context).pop();
              _initializeGame();
            },
            child: const Text('لعب مرة أخرى'),
          ),
        ],
      ),
    );
  }

  void _showMissionCompletedDialog(String missionId, int reward) {
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('تم إنجاز المهمة!'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Icon(Icons.check_circle, color: Colors.green, size: 64),
            const SizedBox(height: 16),
            Text('المهمة: $missionId'),
            Text('المكافأة: $reward نقطة'),
          ],
        ),
        actions: [
          ElevatedButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('متابعة'),
          ),
        ],
      ),
    );
  }

  void _showAchievementDialog(String achievementId) {
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('إنجاز جديد!'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Icon(Icons.emoji_events, color: Colors.amber, size: 64),
            const SizedBox(height: 16),
            Text('تم فتح: $achievementId'),
          ],
        ),
        actions: [
          ElevatedButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('رائع!'),
          ),
        ],
      ),
    );
  }

  void _showErrorDialog(String error) {
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('خطأ'),
        content: Text(error),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('موافق'),
          ),
        ],
      ),
    );
  }

  String _formatTime(double seconds) {
    final minutes = (seconds / 60).floor();
    final remainingSeconds = (seconds % 60).floor();
    return '${minutes.toString().padLeft(2, '0')}:${remainingSeconds.toString().padLeft(2, '0')}';
  }

  @override
  Widget build(BuildContext context) {
    return WillPopScope(
      onWillPop: () async {
        if (!_isGamePaused && _isUnityLoaded) {
          _pauseGame();
          return false;
        }
        return true;
      },
      child: Scaffold(
        body: Stack(
          children: [
            // Unity Game View - Full Screen
            UnityWidget(
              onUnityCreated: (controller) {
                _unityController = controller;
                UnityService.setController(controller);
                setState(() {
                  _isUnityLoaded = true;
                });
              },
              onUnityMessage: (message) {
                UnityService.handleUnityMessage(message);
              },
              onUnitySceneLoaded: (scene) {
                print('Unity scene loaded: $scene');
              },
              fullscreen: true, // 🔥 ملء الشاشة الكامل
              useAndroidViewSurface: true,
              borderRadius: BorderRadius.zero,
            ),
            
            // Game UI Overlay
            if (_isUnityLoaded && !_isLoading && !_isGamePaused)
              GameUIOverlay(
                score: _currentScore,
                time: _gameTime,
                health: _carHealth,
                mission: _currentMission,
                onPause: _pauseGame,
              ),
            
            // Pause Menu
            if (_isGamePaused)
              PauseMenu(
                onResume: _resumeGame,
                onRestart: () {
                  _resumeGame();
                  _initializeGame();
                },
                onExit: _exitGame,
              ),
            
            // Loading Overlay
            if (_isLoading)
              LoadingOverlay(
                message: _loadingMessage,
              ),
          ],
        ),
      ),
    );
  }
}

