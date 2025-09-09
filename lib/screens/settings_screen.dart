import 'package:flutter/material.dart';

class SettingsScreen extends StatelessWidget {
  const SettingsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("الإعدادات")),
      body: ListView(
        children: const [
          ListTile(title: Text("🎵 صوت المحركات")),
          ListTile(title: Text("🎚️ مستوى الصوت")),
          ListTile(title: Text("🎮 إعدادات التحكم")),
          ListTile(title: Text("🎨 جودة الرسومات")),
        ],
      ),
    );
  }
}