import 'package:flutter/foundation.dart';
import 'package:shared_preferences/shared_preferences.dart';
import '../models/car.dart';
import '../services/car_service.dart';

class GameProvider extends ChangeNotifier {
  Car? _selectedCar;
  List<Car> _availableCars = [];
  bool _isLoading = false;
  int _playerCoins = 10000;
  int _playerLevel = 1;
  int _playerXP = 0;

  Car? get selectedCar => _selectedCar;
  List<Car> get availableCars => _availableCars;
  bool get isLoading => _isLoading;
  int get playerCoins => _playerCoins;
  int get playerLevel => _playerLevel;
  int get playerXP => _playerXP;

  GameProvider() {
    _initializeGame();
  }

  Future<void> _initializeGame() async {
    _isLoading = true;
    notifyListeners();

    try {
      await _loadGameData();
      await _loadCars();
    } catch (e) {
      debugPrint('Error initializing game: $e');
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> _loadGameData() async {
    final prefs = await SharedPreferences.getInstance();
    _playerCoins = prefs.getInt('player_coins') ?? 10000;
    _playerLevel = prefs.getInt('player_level') ?? 1;
    _playerXP = prefs.getInt('player_xp') ?? 0;
    
    final selectedCarId = prefs.getString('selected_car_id');
    if (selectedCarId != null) {
      // Will be set after loading cars
    }
  }

  Future<void> _loadCars() async {
    _availableCars = await CarService.getAvailableCars();
    
    // Set default selected car if none selected
    if (_selectedCar == null && _availableCars.isNotEmpty) {
      _selectedCar = _availableCars.first;
    }
    
    // Load selected car from preferences
    final prefs = await SharedPreferences.getInstance();
    final selectedCarId = prefs.getString('selected_car_id');
    if (selectedCarId != null) {
      final car = _availableCars.firstWhere(
        (car) => car.id == selectedCarId,
        orElse: () => _availableCars.first,
      );
      _selectedCar = car;
    }
  }

  Future<void> selectCar(Car car) async {
    if (car.isUnlocked) {
      _selectedCar = car;
      notifyListeners();
      
      // Save to preferences
      final prefs = await SharedPreferences.getInstance();
      await prefs.setString('selected_car_id', car.id);
    }
  }

  Future<bool> purchaseCar(Car car) async {
    if (_playerCoins >= car.price && !car.isUnlocked) {
      _playerCoins -= car.price;
      
      // Update car in list
      final index = _availableCars.indexWhere((c) => c.id == car.id);
      if (index != -1) {
        _availableCars[index] = car.copyWith(isUnlocked: true);
      }
      
      notifyListeners();
      
      // Save to preferences
      final prefs = await SharedPreferences.getInstance();
      await prefs.setInt('player_coins', _playerCoins);
      await prefs.setStringList('unlocked_cars', 
        _availableCars.where((c) => c.isUnlocked).map((c) => c.id).toList());
      
      return true;
    }
    return false;
  }

  void addCoins(int amount) {
    _playerCoins += amount;
    notifyListeners();
    _saveGameData();
  }

  void addXP(int amount) {
    _playerXP += amount;
    
    // Check for level up
    final requiredXP = _playerLevel * 1000;
    if (_playerXP >= requiredXP) {
      _playerLevel++;
      _playerXP -= requiredXP;
      addCoins(500); // Bonus coins for leveling up
    }
    
    notifyListeners();
    _saveGameData();
  }

  Future<void> _saveGameData() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.setInt('player_coins', _playerCoins);
    await prefs.setInt('player_level', _playerLevel);
    await prefs.setInt('player_xp', _playerXP);
  }

  Future<void> resetGameData() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.clear();
    
    _playerCoins = 10000;
    _playerLevel = 1;
    _playerXP = 0;
    _selectedCar = null;
    
    await _loadCars();
    notifyListeners();
  }
}

