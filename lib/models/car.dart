class Car {
  final String id;
  final String name;
  final String nameKey;
  final String imagePath;
  final String modelPath;
  final CarStats stats;
  final bool isUnlocked;
  final int price;
  final String description;

  Car({
    required this.id,
    required this.name,
    required this.nameKey,
    required this.imagePath,
    required this.modelPath,
    required this.stats,
    this.isUnlocked = false,
    this.price = 0,
    this.description = '',
  });

  Car copyWith({
    String? id,
    String? name,
    String? nameKey,
    String? imagePath,
    String? modelPath,
    CarStats? stats,
    bool? isUnlocked,
    int? price,
    String? description,
  }) {
    return Car(
      id: id ?? this.id,
      name: name ?? this.name,
      nameKey: nameKey ?? this.nameKey,
      imagePath: imagePath ?? this.imagePath,
      modelPath: modelPath ?? this.modelPath,
      stats: stats ?? this.stats,
      isUnlocked: isUnlocked ?? this.isUnlocked,
      price: price ?? this.price,
      description: description ?? this.description,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'nameKey': nameKey,
      'imagePath': imagePath,
      'modelPath': modelPath,
      'stats': stats.toJson(),
      'isUnlocked': isUnlocked,
      'price': price,
      'description': description,
    };
  }

  factory Car.fromJson(Map<String, dynamic> json) {
    return Car(
      id: json['id'],
      name: json['name'],
      nameKey: json['nameKey'],
      imagePath: json['imagePath'],
      modelPath: json['modelPath'],
      stats: CarStats.fromJson(json['stats']),
      isUnlocked: json['isUnlocked'] ?? false,
      price: json['price'] ?? 0,
      description: json['description'] ?? '',
    );
  }
}

class CarStats {
  final double speed;
  final double acceleration;
  final double handling;
  final double braking;

  CarStats({
    required this.speed,
    required this.acceleration,
    required this.handling,
    required this.braking,
  });

  Map<String, dynamic> toJson() {
    return {
      'speed': speed,
      'acceleration': acceleration,
      'handling': handling,
      'braking': braking,
    };
  }

  factory CarStats.fromJson(Map<String, dynamic> json) {
    return CarStats(
      speed: json['speed']?.toDouble() ?? 0.0,
      acceleration: json['acceleration']?.toDouble() ?? 0.0,
      handling: json['handling']?.toDouble() ?? 0.0,
      braking: json['braking']?.toDouble() ?? 0.0,
    );
  }
}