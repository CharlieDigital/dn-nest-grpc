import {
  Contact,
  ContactsServiceClient,
  ContactsServiceDefinition,
} from './grpc/services';
import { Controller, Get } from '@nestjs/common';
import { AppService } from './app.service';
import { createChannel, createClient } from 'nice-grpc';

@Controller()
export class AppController {
  constructor(private readonly appService: AppService) {}

  @Get()
  async getHello(): Promise<string> {
    const channel = createChannel('127.0.0.1:5001');

    const serviceClient: ContactsServiceClient = createClient(
      ContactsServiceDefinition,
      channel,
    );

    const contact = Contact.create({
      Id: '123',
      Email: 'chuck@usemotion.com',
      Name: 'Charles Chen',
    });

    await serviceClient.addContact(contact);

    return this.appService.getHello();
  }
}
