#!/bin/bash
# rabbitmq-init.sh

sleep 10 # RabbitMQ'nun başlaması için bekle

# Guest kullanıcısını tüm host'lardan erişime aç (geliştirme için)
#rabbitmqctl set_permissions -p / guest ".*" ".*" ".*"

# Servisler için özel kullanıcılar oluştur
rabbitmqctl add_user order_service order_password
rabbitmqctl set_permissions -p / order_service ".*" ".*" ".*"
rabbitmqctl set_user_tags order_service administrator

rabbitmqctl add_user payment_service payment_password
rabbitmqctl set_permissions -p / payment_service ".*" ".*" ".*"
rabbitmqctl set_user_tags payment_service administrator

rabbitmqctl add_user product_service product_password
rabbitmqctl set_permissions -p / product_service ".*" ".*" ".*"
rabbitmqctl set_user_tags product_service administrator