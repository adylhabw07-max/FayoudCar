import 'package:flutter/material.dart';
import 'package:flutter_staggered_animations/flutter_staggered_animations.dart';

class GameUIOverlay extends StatefulWidget {
  final double score;
  final double time;
  final double health;
  final String mission;
  final VoidCallback onPause;

  const GameUIOverlay({
    super.key,
    required this.score,
    required this.time,
    required this.health,
    required this.mission,
    required this.onPause,
  });

  @override
  State<GameUIOverlay> createState() => _GameUIOverlayState();
}

class _GameUIOverlayState extends State<GameUIOverlay>
    with TickerProviderStateMixin {
  late AnimationController _healthAnimationController;
  late AnimationController _scoreAnimationController;
  late Animation<double> _healthAnimation;
  late Animation<double> _scoreAnimation;
  
  double _previousScore = 0;
  double _previousHealth = 100;

  @override
  void initState() {
    super.initState();
    
    _healthAnimationController = AnimationController(
      duration: const Duration(milliseconds: 500),
      vsync: this,
    );
    
    _scoreAnimationController = AnimationController(
      duration: const Duration(milliseconds: 300),
      vsync: this,
    );
    
    _healthAnimation = Tween<double>(
      begin: 0,
      end: 1,
    ).animate(CurvedAnimation(
      parent: _healthAnimationController,
      curve: Curves.easeInOut,
    ));
    
    _scoreAnimation = Tween<double>(
      begin: 1,
      end: 1.2,
    ).animate(CurvedAnimation(
      parent: _scoreAnimationController,
      curve: Curves.elasticOut,
    ));
    
    _previousScore = widget.score;
    _previousHealth = widget.health;
  }

  @override
  void didUpdateWidget(GameUIOverlay oldWidget) {
    super.didUpdateWidget(oldWidget);
    
    // Animate health changes
    if (widget.health != _previousHealth) {
      _healthAnimationController.forward(from: 0);
      _previousHealth = widget.health;
    }
    
    // Animate score changes
    if (widget.score != _previousScore) {
      _scoreAnimationController.forward().then((_) {
        _scoreAnimationController.reverse();
      });
      _previousScore = widget.score;
    }
  }

  @override
  void dispose() {
    _healthAnimationController.dispose();
    _scoreAnimationController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Padding(
        padding: const EdgeInsets.all(16.0),
        child: AnimationLimiter(
          child: Column(
            children: AnimationConfiguration.toStaggeredList(
              duration: const Duration(milliseconds: 600),
              childAnimationBuilder: (widget) => SlideAnimation(
                horizontalOffset: 50.0,
                child: FadeInAnimation(child: widget),
              ),
              children: [
                // Top UI Row
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    // Score Display
                    _buildScoreWidget(),
                    
                    // Pause Button
                    _buildPauseButton(),
                  ],
                ),
                
                const SizedBox(height: 16),
                
                // Health Bar
                _buildHealthBar(),
                
                const SizedBox(height: 16),
                
                // Mission Display
                if (widget.mission.isNotEmpty)
                  _buildMissionWidget(),
                
                const Spacer(),
                
                // Bottom UI
                _buildBottomUI(),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildScoreWidget() {
    return AnimatedBuilder(
      animation: _scoreAnimation,
      builder: (context, child) {
        return Transform.scale(
          scale: _scoreAnimation.value,
          child: Container(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
            decoration: BoxDecoration(
              color: Colors.black.withOpacity(0.7),
              borderRadius: BorderRadius.circular(20),
              border: Border.all(color: Colors.amber, width: 2),
            ),
            child: Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                const Icon(
                  Icons.stars,
                  color: Colors.amber,
                  size: 20,
                ),
                const SizedBox(width: 8),
                Text(
                  '${widget.score.toInt()}',
                  style: const TextStyle(
                    color: Colors.white,
                    fontSize: 18,
                    fontWeight: FontWeight.bold,
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  Widget _buildPauseButton() {
    return Container(
      decoration: BoxDecoration(
        color: Colors.black.withOpacity(0.7),
        shape: BoxShape.circle,
        border: Border.all(color: Colors.white, width: 2),
      ),
      child: IconButton(
        onPressed: widget.onPause,
        icon: const Icon(
          Icons.pause,
          color: Colors.white,
          size: 24,
        ),
      ),
    );
  }

  Widget _buildHealthBar() {
    return AnimatedBuilder(
      animation: _healthAnimation,
      builder: (context, child) {
        return Container(
          width: double.infinity,
          height: 12,
          decoration: BoxDecoration(
            color: Colors.black.withOpacity(0.7),
            borderRadius: BorderRadius.circular(6),
            border: Border.all(color: Colors.white, width: 1),
          ),
          child: ClipRRect(
            borderRadius: BorderRadius.circular(5),
            child: Stack(
              children: [
                // Background
                Container(
                  width: double.infinity,
                  color: Colors.red.withOpacity(0.3),
                ),
                
                // Health Fill
                FractionallySizedBox(
                  widthFactor: widget.health / 100,
                  child: Container(
                    decoration: BoxDecoration(
                      gradient: LinearGradient(
                        colors: [
                          widget.health > 50 ? Colors.green : Colors.red,
                          widget.health > 50 ? Colors.lightGreen : Colors.orange,
                        ],
                      ),
                    ),
                  ),
                ),
                
                // Health Text
                Center(
                  child: Text(
                    '${widget.health.toInt()}%',
                    style: const TextStyle(
                      color: Colors.white,
                      fontSize: 10,
                      fontWeight: FontWeight.bold,
                      shadows: [
                        Shadow(
                          color: Colors.black,
                          offset: Offset(1, 1),
                          blurRadius: 2,
                        ),
                      ],
                    ),
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  Widget _buildMissionWidget() {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: Colors.blue.withOpacity(0.8),
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: Colors.lightBlue, width: 2),
      ),
      child: Row(
        children: [
          const Icon(
            Icons.flag,
            color: Colors.white,
            size: 20,
          ),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              widget.mission,
              style: const TextStyle(
                color: Colors.white,
                fontSize: 14,
                fontWeight: FontWeight.w500,
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildBottomUI() {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        // Time Display
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          decoration: BoxDecoration(
            color: Colors.black.withOpacity(0.7),
            borderRadius: BorderRadius.circular(16),
            border: Border.all(color: Colors.white, width: 1),
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Icon(
                Icons.timer,
                color: Colors.white,
                size: 16,
              ),
              const SizedBox(width: 4),
              Text(
                _formatTime(widget.time),
                style: const TextStyle(
                  color: Colors.white,
                  fontSize: 14,
                  fontWeight: FontWeight.bold,
                ),
              ),
            ],
          ),
        ),
        
        // Speed Display (placeholder)
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          decoration: BoxDecoration(
            color: Colors.black.withOpacity(0.7),
            borderRadius: BorderRadius.circular(16),
            border: Border.all(color: Colors.green, width: 1),
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Icon(
                Icons.speed,
                color: Colors.green,
                size: 16,
              ),
              const SizedBox(width: 4),
              const Text(
                '120 km/h',
                style: TextStyle(
                  color: Colors.white,
                  fontSize: 14,
                  fontWeight: FontWeight.bold,
                ),
              ),
            ],
          ),
        ),
      ],
    );
  }

  String _formatTime(double seconds) {
    final minutes = (seconds / 60).floor();
    final remainingSeconds = (seconds % 60).floor();
    return '${minutes.toString().padLeft(2, '0')}:${remainingSeconds.toString().padLeft(2, '0')}';
  }
}

