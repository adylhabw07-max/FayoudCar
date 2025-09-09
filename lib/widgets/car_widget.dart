import 'package:flutter/material.dart';
import '../models/car.dart';

class CarWidget extends StatelessWidget {
  final Car car;
  final VoidCallback onSelect;

  const CarWidget({super.key, required this.car, required this.onSelect});

  @override
  Widget build(BuildContext context) {
    return Card(
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
      elevation: 6,
      child: Column(
        children: [
          Expanded(child: Image.asset(car.imagePath, fit: BoxFit.contain)),
          Text(car.name, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.bold)),
          Text(car.brand, style: const TextStyle(color: Colors.grey)),
          ElevatedButton(
            onPressed: onSelect,
            child: const Text("اختر السيارة"),
          )
        ],
      ),
    );
  }
}