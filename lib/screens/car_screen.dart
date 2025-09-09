import 'package:flutter/material.dart';
import '../services/car_service.dart';
import '../widgets/car_widget.dart';

class CarScreen extends StatelessWidget {
  final carService = CarService();

  CarScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final cars = carService.getCars();

    return Scaffold(
      appBar: AppBar(title: const Text("اختر سيارتك")),
      body: GridView.builder(
        padding: const EdgeInsets.all(16),
        gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
          crossAxisCount: 2,
          childAspectRatio: 0.75,
        ),
        itemCount: cars.length,
        itemBuilder: (context, index) {
          return CarWidget(
            car: cars[index],
            onSelect: () {
              ScaffoldMessenger.of(context).showSnackBar(
                SnackBar(content: Text("${cars[index].name} تم اختيارها!")),
              );
            },
          );
        },
      ),
    );
  }
}